namespace UltraGaugeNeedle
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージ リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            Infragistics.UltraGauge.Resources.RadialGauge radialGauge2 = new Infragistics.UltraGauge.Resources.RadialGauge();
            Infragistics.UltraGauge.Resources.SolidFillBrushElement solidFillBrushElement5 = new Infragistics.UltraGauge.Resources.SolidFillBrushElement();
            Infragistics.UltraGauge.Resources.RadialGaugeScale radialGaugeScale2 = new Infragistics.UltraGauge.Resources.RadialGaugeScale();
            Infragistics.UltraGauge.Resources.NumericAxis numericAxis2 = new Infragistics.UltraGauge.Resources.NumericAxis();
            Infragistics.UltraGauge.Resources.SolidFillBrushElement solidFillBrushElement6 = new Infragistics.UltraGauge.Resources.SolidFillBrushElement();
            Infragistics.UltraGauge.Resources.SolidFillBrushElement solidFillBrushElement7 = new Infragistics.UltraGauge.Resources.SolidFillBrushElement();
            Infragistics.UltraGauge.Resources.RadialGaugeNeedle radialGaugeNeedle2 = new Infragistics.UltraGauge.Resources.RadialGaugeNeedle();
            Infragistics.UltraGauge.Resources.SolidFillBrushElement solidFillBrushElement8 = new Infragistics.UltraGauge.Resources.SolidFillBrushElement();
            this.ultraGauge1 = new Infragistics.Win.UltraWinGauge.UltraGauge();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ultraGauge1
            // 
            this.ultraGauge1.Dock = System.Windows.Forms.DockStyle.Fill;
            solidFillBrushElement5.Color = System.Drawing.Color.LightSteelBlue;
            radialGauge2.Dial.BrushElements.Add(solidFillBrushElement5);
            numericAxis2.EndValue = 100D;
            numericAxis2.TickmarkInterval = 5D;
            radialGaugeScale2.Axes.Add(numericAxis2);
            radialGaugeScale2.EndAngle = 430D;
            solidFillBrushElement6.Color = System.Drawing.Color.Black;
            radialGaugeScale2.Labels.BrushElements.Add(solidFillBrushElement6);
            solidFillBrushElement7.Color = System.Drawing.Color.Black;
            radialGaugeScale2.MajorTickmarks.BrushElements.Add(solidFillBrushElement7);
            radialGaugeScale2.MajorTickmarks.StrokeElement.Color = System.Drawing.Color.Black;
            solidFillBrushElement8.Color = System.Drawing.Color.Black;
            radialGaugeNeedle2.BrushElements.Add(solidFillBrushElement8);
            radialGaugeNeedle2.Precision = 0D;
            radialGaugeNeedle2.Value = 50D;
            radialGaugeScale2.Markers.Add(radialGaugeNeedle2);
            radialGaugeScale2.MinorTickmarks.Frequency = 0.5D;
            radialGaugeScale2.StartAngle = 110D;
            radialGauge2.Scales.Add(radialGaugeScale2);
            this.ultraGauge1.Gauges.Add(radialGauge2);
            this.ultraGauge1.Location = new System.Drawing.Point(0, 0);
            this.ultraGauge1.Name = "ultraGauge1";
            this.ultraGauge1.Size = new System.Drawing.Size(473, 435);
            this.ultraGauge1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(133, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "値の変更";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(473, 435);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ultraGauge1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private Infragistics.Win.UltraWinGauge.UltraGauge ultraGauge1;
        private System.Windows.Forms.Button button1;
    }
}

