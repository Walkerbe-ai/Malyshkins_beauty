using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Malyshkins_beauty.Models
{
	public class TimerModels
	{
		public event EventHandler Tick;

		private readonly DispatcherTimer timer;

		public TimerModels(TimeSpan interval)
		{
			timer = new DispatcherTimer();
			timer.Interval = interval;
			timer.Tick += Timer_Tick;
		}

		public void Start()
		{
			timer.Start();
		}

		public void Stop()
		{
			timer.Stop();
		}

		private void Timer_Tick(object sender, EventArgs e)
		{
			Tick?.Invoke(this, EventArgs.Empty);
		}
	}
}
