using Malyshkins_beauty.Services;

namespace Malyshkins_beauty.Models
{
    public class UserModels :User, INotifyPropertyChanged
	{
        public DelegateCommand AddServiceCommand => new(() =>
		{
            Global.Employees.Clear();
            Global.Employees.Add(new Users
            {
                Surname = Surname,
                Name = Name,
				ID = IdUser
            });
			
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
