using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6;

public interface ITransactionLogger
{
    void Log(string accountNumber, string operation, double amount);
}
