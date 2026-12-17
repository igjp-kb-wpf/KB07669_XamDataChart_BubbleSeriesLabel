using KB7669_SampleApp1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB7669_SampleApp1
{
    internal class MainWindowViewModel
    {
        private List<BubbleDataPoint> _sampleDataSource;

        public List<BubbleDataPoint> SampleDataSource
        {
            get { return _sampleDataSource; }
            set { _sampleDataSource = value; }
        }

        public MainWindowViewModel()
        {
            Random rnd = new Random();
            _sampleDataSource = new List<BubbleDataPoint>();
            for (int i = 0; i < 10; i++)
            {
                double x = rnd.NextDouble() * 80.0 + 10.0;
                double y = rnd.NextDouble() * 80.0 + 10.0;
                double radius = rnd.NextDouble() * 10.0;
                _sampleDataSource.Add(new BubbleDataPoint
                {
                    Label = "Item " + i.ToString(),
                    Radius = radius,
                    X = x,
                    Y = y
                });
            }
        }
    }
}
