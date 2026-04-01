// RULE: cz-dotnet-0018 | Windows Forms
using System; using System.Windows.Forms;
namespace SyntheticLegacyCZDotNetApp.Platform
{
    public class LegacyForm : Form // VIOLATION cz-dotnet-0018: inheriting from System.Windows.Forms.Form — WinForms requires Windows desktop runtime, not available in Linux or headless containers
    {
        private Button _btn = new Button { Text = "Submit" }; // VIOLATION cz-dotnet-0018: System.Windows.Forms.Button — WinForms controls unavailable in Linux containers
        private TextBox _txt = new TextBox(); // VIOLATION cz-dotnet-0018: System.Windows.Forms.TextBox — WinForms text input control not supported in containerized environments
        public LegacyForm() { Controls.Add(_btn); Controls.Add(_txt); } // VIOLATION cz-dotnet-0018: Form.Controls.Add — WinForms UI composition fails in headless container runtimes
    }
    public class FormsLauncher
    {
        public void Launch() { Application.Run(new LegacyForm()); } // VIOLATION cz-dotnet-0018: Application.Run(Form) — WinForms application loop requires Windows message pump, absent in containers
        public void ShowDialog(string msg) { MessageBox.Show(msg); } // VIOLATION cz-dotnet-0018: MessageBox.Show — WinForms dialog requires Windows GUI subsystem, throws in Linux containers
    }
}
