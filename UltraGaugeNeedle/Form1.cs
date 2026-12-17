using Infragistics.UltraGauge.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UltraGaugeNeedle
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var gauge1 = this.ultraGauge1.Gauges[0] as RadialGauge;
            var currentVal = (double)gauge1.Scales[0].Markers[0].Value;
            if(currentVal == 100)
            {
                currentVal = -1;
            }
            // 新しい値を設定
            gauge1.Scales[0].Markers[0].Value = currentVal + 1;
        }
    }
}
