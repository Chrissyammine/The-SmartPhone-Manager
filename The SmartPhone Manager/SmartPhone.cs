using System;
using System.Collections.Generic;
using System.Text;

namespace The_SmartPhone_Manager
{
	public class SmartPhone
	{
		#region private member variables
		private string _brand;
		private string _model;
		private int _batteryLevel;
		private bool _isOn;
		#endregion

		#region properties

		public string Brand
		{
			get { return _brand; }
		}

		public string Model
		{
			get { return _model; }
		}

		public int BatteryLevel
		{
			get { return _batteryLevel; }
			set
			{
				if (value < 0)
					_batteryLevel = 0;
				else if (value > 100)
					_batteryLevel = 100;
				else
					_batteryLevel = value;
			}
		}

		public bool ison
		{
			get
			{
				return _isOn;
			}
			set
			{
				_isOn = value;
			}
		}
		#endregion

		#region consturctors

		public SmartPhone()
		{
			_brand = "Unknown";
			_model = "Generic";
			_batteryLevel = 0;
			_isOn = false;
		}

		public SmartPhone(string brand, string model)
		{
			_brand = brand;
			_model = model;
			_batteryLevel = 0;
			_isOn = false;
		}

		#endregion

		#region Methods

		public void Charge()
		{
		if(_batteryLevel < 100)
				_batteryLevel += 10;
			
		}

		public void charge(int amount)
		{ BatteryLevel += amount; }

		public void TogglePower()
		{
			ison = !ison;
		}
		public string GetSpecs()
		{
			return ("Brand: " + Brand + "\nModel: " + Model + "\nBattery: " + BatteryLevel + "%" + "\nPower: " + (_isOn ? "On" : "Off"));
		}
	}
		#endregion
}
