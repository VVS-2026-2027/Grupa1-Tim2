import http from 'k6/http';
import { check, fail, sleep } from 'k6';

const BASE_URL = 'https://thinking-tester-contact-list.herokuapp.com';

export const options = {
  stages: [
    { duration: '1m', target: 20 },  // ramp-up: 0 -> 20 korisnika
    { duration: '1m30s', target: 20 }, // stabilno opterecenje
    { duration: '30s', target: 0 },  // ramp-down: 20 -> 0 korisnika
  ],
  thresholds: {
    http_req_failed: ['rate<0.01'],    // manje od 1% neuspjelih zahtjeva
    http_req_duration: ['p(95)<1000'], // 95% zahtjeva brze od 1 s
  },
};

function parametri(token, naziv) {
  return {
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`,
    },
    tags: { name: naziv },
  };
}

// Izvrsava se jednom prije testa: registruje privremenog korisnika
export function setup() {
  const korisnik = {
    firstName: 'Load',
    lastName: 'Test',
    email: `load.test.${Date.now()}@example.com`,
    password: `Lt-${Math.random().toString(36).slice(2, 12)}`,
  };
  const res = http.post(`${BASE_URL}/users`, JSON.stringify(korisnik), {
    headers: { 'Content-Type': 'application/json' },
    tags: { name: 'POST /users' },
  });
  if (res.status !== 201) {
    fail(`Registracija nije uspjela: status ${res.status}`);
  }
  return { token: res.json('token') };
}

// Scenarij koji svaki virtuelni korisnik ponavlja tokom testa
export default function (data) {
  const lista = http.get(`${BASE_URL}/contacts`, parametri(data.token, 'GET /contacts'));
  check(lista, { 'lista kontakata: status 200': (r) => r.status === 200 });
  sleep(1);

  const kontakt = {
    firstName: 'Amar',
    lastName: `Test${__VU}`,
    email: 'amar@example.com',
    phone: '8005555555',
  };
  const novi = http.post(
    `${BASE_URL}/contacts`,
    JSON.stringify(kontakt),
    parametri(data.token, 'POST /contacts')
  );
  const dodan = check(novi, { 'dodavanje kontakta: status 201': (r) => r.status === 201 });
  sleep(1);
  if (!dodan) {
    return; // bez ID-a kontakta nema smisla nastaviti
  }

  const url = `${BASE_URL}/contacts/${novi.json('_id')}`;
  const jedan = http.get(url, parametri(data.token, 'GET /contacts/{id}'));
  check(jedan, { 'jedan kontakt: status 200': (r) => r.status === 200 });
  sleep(1);

  const obrisan = http.del(url, null, parametri(data.token, 'DELETE /contacts/{id}'));
  check(obrisan, { 'brisanje kontakta: status 200': (r) => r.status === 200 });
  sleep(1);
}

// Izvrsava se jednom nakon testa: brise privremenog korisnika
export function teardown(data) {
  const res = http.del(`${BASE_URL}/users/me`, null, parametri(data.token, 'DELETE /users/me'));
  check(res, { 'brisanje korisnika: status 200': (r) => r.status === 200 });
}
