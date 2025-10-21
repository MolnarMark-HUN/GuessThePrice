using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using GuessThePrice.Model;

namespace GuessThePrice.ViewModel
{
    public class GuessThePriceViewModel : ViewModelBase
    {
        public GuessThePriceModel _model;
        public int _minprice;
        public int _maxprice;
        public string _actualprice;
        private int _opppriceguess;
        private int playerpriceguess;
        private string winnertext;
        public int MinPrice
        {
            get { return _minprice; }
            set
            {
                if (value != _minprice)
                {
                    _minprice = value;
                    OnPropertyChanged(nameof(MinPrice));
                }
            }
        }
        public int MaxPrice
        {
            get { return _maxprice; }
            set
            {
                if (value != _maxprice)
                {
                    _maxprice = value;
                    OnPropertyChanged(nameof(MaxPrice));
                }
            }
        }
        public string AcutalPrice
        {
            get { return _actualprice; }
            set
            {
                if (value != _actualprice)
                {
                    _actualprice = value;
                    OnPropertyChanged(nameof(AcutalPrice));
                }
            }
        }
        public int OppPriceGuess
        {
            get { return _opppriceguess; }
            set
            {
                if (value != _opppriceguess)
                {
                    _opppriceguess = value;
                    OnPropertyChanged(nameof(OppPriceGuess));
                }
            }
        }
        public int PlayerPriceGuess
        {
            get { return playerpriceguess; }
            set
            {
                if (playerpriceguess!=value)
                {
                    playerpriceguess = value;
                    OnPropertyChanged(nameof(PlayerPriceGuess));
                }
            }
        }
        public string WinnerText
        {
            get
            {
                return winnertext;
            }
            set
            {
                if (winnertext != value)
                {
                    winnertext = value;
                    OnPropertyChanged(nameof(WinnerText));
                }
            }
        }
        public RelayCommand NextRoundCommand { get; set; }
        public  RelayCommand PlayerGuessCommand { get; set; }
        public GuessThePriceViewModel( GuessThePriceModel model) 
        {
            _model = model;
            NextRoundCommand = new RelayCommand(_model.NextRound);
            //PlayerGuessCommand = new RelayCommand(_model.AfterPlayerGuess);

            //_model.SetUpNextRound += _model.NextRound;
            _model.SetUpNextRound += setter;
            _model.NextRound();
            playerpriceguess = 0;
        }
        public void setPrices(GuessThePriceEventArgs g)
        {
            MinPrice = g.MinPrice;
            MaxPrice = g.MaxPrice;
            AcutalPrice =g.AcutalPrice;
        }
        private void setter(object? sender, GuessThePriceEventArgs e)
        {

        }

    }
}
