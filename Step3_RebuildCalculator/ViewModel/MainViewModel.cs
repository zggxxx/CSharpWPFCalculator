using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Step3_RebuildCalculator.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace Step3_RebuildCalculator.ViewModel
{
	public partial class MainViewModel:ObservableObject
	{
		private readonly StringBuilder inputBuilder = new StringBuilder();
		private readonly ICalculator _calculator;
		[ObservableProperty]
		private string _input;
		[ObservableProperty]
		private string _msg;
		public MainViewModel(ICalculator calculator)
		{
			_calculator = calculator;
		}
		[RelayCommand]
		public void KeysInput(string appendStr)
		{ 
			inputBuilder.Append(appendStr);
			Input = inputBuilder.ToString();
			Msg = string.Empty;
		}
		[RelayCommand]
		public void KeysEqual() 
		{
			if (!string.IsNullOrEmpty(Input))
			{
				try
				{
					string result = _calculator.Calculate(Input).ToString("0.####");
					Input = result;
					inputBuilder.Clear();
					inputBuilder.Append(result);
				}
				catch (Exception e)
				{
					Msg = e.Message;
				}
			}
		}
		[RelayCommand]
		public void KeysBack() 
		{ 
			if(inputBuilder.Length > 0)
			{
				inputBuilder.Remove(inputBuilder.Length - 1, 1);
				Input = inputBuilder.ToString();
				Msg = string.Empty;
			}
		}
		[RelayCommand]
		public void KeysClearn() { inputBuilder.Clear();Input = inputBuilder.ToString(); Msg = string.Empty; }
	}
}
