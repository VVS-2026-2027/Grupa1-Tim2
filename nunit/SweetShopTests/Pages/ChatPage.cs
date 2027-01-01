using OpenQA.Selenium;

namespace SweetShopTests.Pages;

public class ChatPage : BasePage
{
    public ChatPage Open() { Go("sweets"); Click(By.Id("sweetChatLauncher")); return this; }

    public bool InputEnabled => Find(By.Id("sweetChatInput")).Enabled;

    public string Ask(string question)
    {
        Type(By.Id("sweetChatInput"), question + Keys.Enter);
        return Find(By.CssSelector(".sweet-chat-message.bot")).Text;
    }
}
