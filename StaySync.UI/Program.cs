using StaySync.Services;
using StaySync.UI.Forms;

namespace StaySync.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        ServiceContainer.Instance.Initialize();
        Application.Run(new LoginForm());
    }
}
