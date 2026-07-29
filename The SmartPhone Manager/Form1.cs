namespace The_SmartPhone_Manager
{
	public partial class form1 : Form
	{
		SmartPhone p2 = new SmartPhone();

		public form1()
		{
			InitializeComponent();
		}

		private void btnCreatePhone_Click(object sender, EventArgs e)
		{
			p2 = new SmartPhone(txtBrand.Text, txtModel.Text);
			string brand = txtBrand.Text;
			string model = txtModel.Text;


		}

		private void btnCharge_Click(object sender, EventArgs e)
		{
			//When clicked, phone will be charged by 10% for each click using Charge() method till 100%
			p2.Charge();
			//Label battery percentage will be updated
			pbBattery.Value = p2.BatteryLevel;
			lblbatterypercentage.Text = Convert.ToString(p2.BatteryLevel);
		}

		private void btnChargeByAmount_Click(object sender, EventArgs e)
		{
			//When clicked, phone will be charged by the amount entered using charge(int amount) method
			int amount = Convert.ToInt32(numAmount.Value);
			p2.charge(amount);
			pbBattery.Value += amount;
			//Label battery percentage will be updated
			lblbatterypercentage.Text = Convert.ToString(p2.BatteryLevel);
		}

		private void btnDisplayStatus_Click(object sender, EventArgs e)
		{
			//When clicked, textbox displaying phone's info will be updated
			lbloutput.Text = p2.GetSpecs();
		}

		private void btnOnOff_Click(object sender, EventArgs e)
		{
			//Turn the phone on and off and track it using method TogglePower()
			p2.TogglePower();
			if (p2.ison)//Disabling and enabling buttons when phone is on or off
			{
				numAmount.Enabled = true;
				btnCharge.Enabled = true;
				btnChargeByAmount.Enabled = true;
				btnOnOff.Text = "ON";
			}
			else
			{
				numAmount.Enabled = false;
				btnCharge.Enabled = false;
				btnChargeByAmount.Enabled = false;
				btnOnOff.Text = "OFF";
			}
		}
	}
}
