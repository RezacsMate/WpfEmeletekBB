using System;
using System.Collections.Generic;
using System.Text;

namespace WpfEmeletekBB.ViewModel
{
    public class EvlevatorViewModel : ViewModelBase
    {
        int _currentFloor = 0;

        string _message = "";
        public int CurrentFloor
        {
            get { return _currentFloor; }
            set
            {
                _currentFloor = value;
                OnPropertyChanged(nameof(CurrentFloor));
            }
        }
        public string Message
        {
            get { return _message; }
            set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }

    }
}
