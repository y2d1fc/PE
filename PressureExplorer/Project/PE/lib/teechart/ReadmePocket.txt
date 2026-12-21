=======================================
 TeeChart.NET version 2

 Copyright (c) 2002-2004
 by Steema Software SL
 All Rights Reserved.

 http://www.steema.com
 http://support.steema.com
 email: general: info@steema.com
 technical support: http://support.steema.com
 newsgroup:news://www.berneda.com/steema.public.teechartfornet.v2
=======================================

TeeChart.Pocket.dll
-------------------
Build 2.0.1986.20442

To use TeeChart.Pocket dll you should reference it in a Compact Framework application 
and create an instance to work with. In other respects coding is similar to that of 
TeeChart's TChart component.

Example:

public Form1()
{
//
// Required for Windows Form Designer support
//
  InitializeComponent();
  c=new TChart();
  c.Width=200;
  c.Height=150;
  c.Top=50;
  c.Left=10;
  c.Series.Add(new Steema.TeeChart.Styles.HorizBar()).FillSampleValues();
  c[0].ColorEach=true;
  Controls.Add(c);
}

See the example project in the Examples folder.

=======================================