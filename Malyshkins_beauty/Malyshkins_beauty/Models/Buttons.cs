namespace Malyshkins_beauty.Models
{
	public class Buttons : INotifyPropertyChanged
	{
        public int ID { get; set; }
		public string Content { get; set; }
        public string Desc { get; set; }
        public int? Cost { get; set; }
		public string Time { get; set; }
        public Visibility Privet { get; set; }
        public SolidColorBrush Color { get; set; }

        public Buttons(string caption, SolidColorBrush color, int? cost, string desc, Visibility privet, string time, int iD)
        {
            this.Content = caption;
            this.Color = color;
            this.Cost = cost;
            this.Desc = desc;
            this.Privet = privet;
            this.Time = time;
            ID = iD;
        }
        public DelegateCommand AddServiceCommand => new(() =>
        {
            if (Color == Brushes.Transparent)
            {
                Color = Brushes.Linen;

                if (!Global.CurrentCart.Any(c => c.NameService.Contains(Content)))
                {
                    Global.CurrentCart.Add(new Cart
                    {
                        NameService = Content,
                        TimeService = Time,
                        CostService = Cost,
                        ID = ID
                    });
                }
            }
            else
            {
                
                Global.CurrentCart.Remove(Global.CurrentCart.First(i => i.ID == ID));
                Color = Brushes.Transparent;
            }
            Debug.WriteLine(Global.CurrentCart.Count(), ID.ToString());

        });

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
