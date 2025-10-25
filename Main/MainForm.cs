using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Main
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		
		public MainForm()
		{
			InitializeComponent();
		}
		
		
		Random rnd = new Random();
		PictureBox testura = new PictureBox();
		int i = 0;
		
		
		void MainFormLoad(object sender, EventArgs e)
		{
			testura.Parent = this;
			testura.SizeMode = PictureBoxSizeMode.StretchImage;
			testura.Image = Image.FromFile("textura.png");
			testura.Location = new Point(0,0);
			testura.Size = new Size(this.ClientSize.Width, this.ClientSize.Height);
			
			GameLoop();
			
//			while (i<10){
//				GameLoop();
//				i++;
//			}
			
		}
		
		
		void GameLoop()
		{
			char randomLetter = (char)rnd.Next('a', 'z' + 1);
			GameObjects balao2 = new GameObjects();
			balao2.Parent = testura;
			balao2.Left = 0;
			balao2.Top = 0;
			balao2.setSize(new Size(100,25));
			balao2.Location = new Point(rnd.Next(0, this.ClientSize.Width), rnd.Next(0, this.ClientSize.Height));
			balao2.Font = new Font("Arial", 16, FontStyle.Bold);
			balao2.setContent(randomLetter);
		}
		
		
		
		
	}
}
