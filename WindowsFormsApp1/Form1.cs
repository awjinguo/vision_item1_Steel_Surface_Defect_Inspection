using Sunny.UI;
using surface_defect.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.view;

namespace WindowsFormsApp1
{
    public partial class Form1 : UIForm
    {
        // 子页面初始化
        #region 子页面初始化
        private image_disply image_Disply = new image_disply();
        private HistorySeach historySeach = new HistorySeach();
        #endregion
        public Form1()
        {
            InitializeComponent();
            FormHelper.FormShow(image_Disply, panel3);
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            FormHelper.FormShow(image_Disply, panel2);
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            FormHelper.FormShow(historySeach, panel2);
        }
    }
}
