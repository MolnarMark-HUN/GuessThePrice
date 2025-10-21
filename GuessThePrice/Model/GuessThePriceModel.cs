using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GuessThePrice.Model
{
    public class GuessThePriceModel
    {
        public int _minprice { get; private set; }
        public int _maxprice { get; private set; }
        public string _actualprice { get; private set; }
        public Random _random;
        private int _opppriceguess { get; set; }
        private string _winndertext {  get; set; }

        public GuessThePriceModel()
        {

            _random = new Random();

        }
        public event EventHandler<GuessThePriceEventArgs> SetUpNextRound;

        public void NextRound()
        {
            _minprice = _random.Next(1, 201);
            _maxprice = _random.Next(900, 1201);
            _actualprice = "????";
            _actualprice = _random.Next(_minprice,_maxprice).ToString();
            _opppriceguess = _random.Next(_minprice, _maxprice);
            SetUpNextRound.Invoke(this,new GuessThePriceEventArgs("",_minprice,_maxprice,_actualprice,_opppriceguess));
        }
        public event EventHandler<GuessThePriceEventArgs> AfterGuess;
       
        public void AfterPlayerGuess(int num)
        {
            if (num<Convert.ToInt32(_actualprice)&&_opppriceguess<Convert.ToInt32(_actualprice)) {
                if (Convert.ToInt32(_actualprice) - num > _opppriceguess)
                {
                    _winndertext = "Player won this round";

                }
                else if (Convert.ToInt32(_actualprice) - num < _opppriceguess) {
                    _winndertext = "The opponent won this round";
                }
                AfterGuess.Invoke(this, new GuessThePriceEventArgs(_winndertext, _minprice, _maxprice, _actualprice, _opppriceguess));
            }
            else if(num>Convert.ToInt32(_actualprice)&&_opppriceguess<Convert.ToInt32(num)){
                _winndertext = "Player won this round";
                AfterGuess.Invoke(this, new GuessThePriceEventArgs(_winndertext,_minprice, _maxprice, _actualprice, _opppriceguess));
            }
            else
            {
                _winndertext = "The opponent won this round";
                AfterGuess.Invoke(this, new GuessThePriceEventArgs(_winndertext,_minprice, _maxprice, _actualprice, _opppriceguess));
            }
        }
    }
}
