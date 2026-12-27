using System;
using System.Windows.Forms;
using Sunny.UI;
namespace surface_defect.Helper
{
    public class FormHelper
    {

        public static void FormShow(UIPage uipage, Panel panel)
        {
            if (panel != null)
            {
                panel.Controls.Clear();
                uipage.Parent = panel;
                uipage.Dock = DockStyle.Fill;
                uipage.Show();
            }

        }


    }
}
