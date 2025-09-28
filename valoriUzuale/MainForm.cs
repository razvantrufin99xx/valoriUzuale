/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 9/26/2025
 * Time: 2:15 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace valoriUzuale
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
		public double rad2()
		{
			//1.414
			return Math.Sqrt(2);
		}
		public double rad3()
		{
			//1.732
			return Math.Sqrt(3);
		}
		public double pi()
		{
			//3.142
			return Math.PI;
		}
		public double picalculat(double circumferintaCerc, double dimatrulCerc)
		{
			return circumferintaCerc/dimatrulCerc;
		}
		public double pisquare()
		{
			//9.8696
			return Math.PI*Math.PI;
		}
		public double squareX(double X)
		{
			return X*X;
		}
		public double cubeX(double X)
		{
			return X*X*X;
		}
		
		public double unusupraPI()
		{
			//1 : pi = 0.31831
			return 1/Math.PI;
		}
		public double sqrtPI()
		{
			//sqrt pi = 1.773
			return Math.Sqrt(Math.PI);
		}
		
		
		public double lgPI()
		{
			//lg pi = 0.49715
			return Math.Log(Math.PI);
		}
		
		public double S(double r)
		{
			//S = pi * r * r
			return pi() * r * r;
		}
		
		public double S2(double d)
		{
			//S = (pi*(d*d))/4
			return (pi() *(d*d))/4;
		}
		
		
		
		public double d(double S)
		{
			//d = sqrt((4*S)/PI)
			return Math.Sqrt((4*S)/pi());
		}
		
		public double d2(double r)
		{
			//d = r+r
			return r+r;
		}
		
		public double Lc(double r)
		{
			//Lc = 2 * PI * r;
			return 2 * pi() * r;
		}
		
		public double Lc2(double d)
		{
			//Lc = pi * d
			return  pi() * d;
		}
		
		
	}
}
