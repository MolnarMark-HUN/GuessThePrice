using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessThePrice.Model
{
    public class GuessThePriceEventArgs
    {
        public int _minprice {  get; private set; }
        public int _maxprice { get; private set; }
        public string _actualprice { get; private set; }
        public int _opppriceguess { get;private set; }
        public string _winnertext { get; private set; }
        public int MinPrice
        {
            get {
            return _minprice;
            }
            set
            {
                if (_minprice != value)
                {
                    _minprice = value;
                }
                
            }
        }
        public int MaxPrice
        {
            get
            {

                return _maxprice;
            }
            set
            {
                if (_maxprice != value)
                {
                    _maxprice = value;
                }

            }
        }
        public string AcutalPrice
        {
            get
            {
                return _actualprice;

            }
            set
            {
                if (_actualprice != value)
                {
                    _actualprice = value;
                }
            }
        }
        public int OppPriceGuess
        {
            get
            {
                return _opppriceguess;
            }
            set
            {
                if (_opppriceguess != value)
                {
                    _opppriceguess = value;

                }

            }
        }
        public string WinnerText
        {
            get
            {
                return _winnertext;
            }
            set
            {
                if (_winnertext != value) ;
            }
        }
        public GuessThePriceEventArgs(string winnertext,int MinPrice,int MaxPrice,string ActualPrice,int OppPriceGuess) 
        {
        
        }


    }
}
