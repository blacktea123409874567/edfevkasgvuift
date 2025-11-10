using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace вудшпфеу
{

    public delegate void AlertDlegate(string message,int priority);


    internal class Alertsystem
    {
        public AlertDlegate[] alertDlegate;

        public int handlercount;

        public Alertsystem(int maxHandlers)
        {
            alertDlegate = new AlertDlegate[maxHandlers];
            handlercount = 0;
        }
        public void AddAlertHandler(AlertDlegate handler) 
        {
            if (handlercount < alertDlegate.Length)
            {
                alertDlegate[handlercount++] = handler;
            }
        }
        public void RemoveAlertHandler(AlertDlegate handler) 
        {
            if (handlercount < alertDlegate.Length)
            {
                alertDlegate[handlercount--] = null;
            }
        }
        public void  SendAlert(string message, int priority)
        {
            for (int i = 0; i < alertDlegate.Length; i++)
            {
                alertDlegate[i]?.Invoke(message, priority);
            }

        }















    }
}
