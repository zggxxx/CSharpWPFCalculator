using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_RebuildCalculator.Service
{
	public interface ICalculator
	{
		decimal Calculate(string expr);
	}
}
