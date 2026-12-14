using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3.Singleton;

public sealed class Settings
{
    private static readonly Settings _instance = new Settings();

    public string Theme { get; set; } = "light";

    private Settings() 
    {
    }


    public static Settings GetInstance()
    {
        return _instance;
    }
}
