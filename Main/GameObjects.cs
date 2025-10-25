using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Main
{
	/// <summary>
	/// Description of GameObjects.
	/// </summary>
	public class GameObjects: Label
	{
				
			
		public GameObjects()
		{
			
		}

		public void setContent(char letra)
		{
			this.Text = letra.ToString();
		}
		
		public void setSize(Size tamanho)
		{
			this.Size = tamanho;
		}
		
		
	}
}
