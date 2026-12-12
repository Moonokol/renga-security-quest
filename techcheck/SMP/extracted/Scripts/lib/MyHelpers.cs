using System.Windows.Forms;

public static class MyHelpers 
{
    public static void ShowMessage(string msg) 
    {
        MessageBox.Show(msg, "Помощник из lib", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
