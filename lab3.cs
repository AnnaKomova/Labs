using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Singleton
            var s1 = Settings.getInstance();
            var s2 = Settings.getInstance();
            Console.WriteLine(s1.Theme);
            Console.WriteLine(s2.Theme);
            Console.WriteLine(ReferenceEquals(s1, s2));
            s1.ChangeTheme();
            Console.WriteLine(s1.Theme);
            Console.WriteLine(s2.Theme);

            //Factory Method
            var fm1 = new FileLoggerFactory();
            var fm2 = new ConsoleLoggerFactory();
            fm1.logMessage("File");
            fm2.logMessage("Console");

            //Abstract Factory
            Application app1 = new Application(new WindowFactory());
            app1.Paint();
            Application app2 = new Application(new MacFactory());
            app2.Paint();

            //Builder
            IPizzaBuilder builder = new HawaiianPizzaBuilder();
            PizzaDirector director = new PizzaDirector(builder);
            director.ConstructPizza();
            Pizza pizza = builder.getResult();
            Console.WriteLine(pizza);
        }
    }


    // Singleton

    public class Settings
    {
        private static Settings _instance;
        private string _theme = "light";

        public string Theme { get { return _theme; } }

        private Settings() { }

        public static Settings getInstance()
        {
            if (_instance == null) _instance = new Settings();
            return _instance;
        }

        public void ChangeTheme() { _theme = "Dark"; }
    }


    // Factory Method

    public interface ILogger
    {
        void Log(string message);
    }
    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Logging to file: " + message);
        }
    }
    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Logging to console: " + message);
        }
    }
    public abstract class LoggerFactory
    {
        public abstract ILogger CreateLogger();
        public void logMessage(string message)
        {
            ILogger logger = CreateLogger();
            logger.Log(message);
        }
    }
    class FileLoggerFactory : LoggerFactory
    {
        public override ILogger CreateLogger()
        {
            return new FileLogger();
        }
    }
    class ConsoleLoggerFactory : LoggerFactory
    {
        public override ILogger CreateLogger()
        {
            return new ConsoleLogger();
        }
    }


    //Abstract Factory
    public interface IButton
    {
        void Paint();
    }
    public class WindowButton : IButton
    {
        public void Paint()
        {
            Console.WriteLine("Windows button.");
        }
    }
    public class MacButton : IButton
    {
        public void Paint()
        {
            Console.WriteLine("Mac button.");
        }
    }
    public interface ICheckBox
    {
        void Paint();
    }
    public class WindowCheckbox : ICheckBox
    {
        void ICheckBox.Paint()
        {
            Console.WriteLine("Windows checkbox.");
        }
    }
    public class MacCheckbox : ICheckBox
    {
        void ICheckBox.Paint()
        {
            Console.WriteLine("Mac checkbox.");
        }
    }

    public interface IGUIFactory
    {
        IButton CreateButton();
        ICheckBox CheckBox();
    }

    class WindowFactory : IGUIFactory
    {
        ICheckBox IGUIFactory.CheckBox()
        {
            return new WindowCheckbox();
        }

        IButton IGUIFactory.CreateButton()
        {
            return new WindowButton();
        }
    }
    class MacFactory : IGUIFactory
    {
        ICheckBox IGUIFactory.CheckBox()
        {
            return new MacCheckbox();
        }

        IButton IGUIFactory.CreateButton()
        {
            return new MacButton();
        }
    }

    public class Application
    {
        private IButton _button;
        private ICheckBox _checkbox;

        public Application(IGUIFactory factory)
        {
            _button = factory.CreateButton();
            _checkbox = factory.CheckBox();
        }
        public void Paint()
        {
            _button.Paint();
            _checkbox.Paint();
        }
    }


    //Builder

    public class Pizza
    {
        private string _dough;
        private string _sauce;
        private string _topping;

        public string Dough => _dough;
        public string Sauce => _sauce;
        public string Topping => _topping;

        public override string ToString()
        {
            return "Pizza{" +
                "dough='" + _dough + '\'' +
                ", sauce='" + _sauce + '\'' +
                ", topping='" + _topping + '\'' +
                '}';
        }

        public void setDough(string dough)
        {
            _dough = dough;
        }

        public void setSauce(string sauce)
        {
            _sauce = sauce;
        }

        public void setTopping(string topping)
        {
            _topping = topping;
        }
    }

    public interface IPizzaBuilder
    {
        void buildDough();
        void buildSauce();
        void buildTopping();
        Pizza getResult();
    }

    public class HawaiianPizzaBuilder : IPizzaBuilder {
        private Pizza _pizza;

        public HawaiianPizzaBuilder()
        {
            _pizza = new Pizza();
        }

        public void buildDough()
        {
            _pizza.setDough("cross");
        }

        public void buildSauce()
        {
            _pizza.setSauce("mild");
        }

        public void buildTopping()
        {
            _pizza.setTopping("ham+pineapple");
        }

        public Pizza getResult()
        {
            return _pizza;
        }
    }
    public class PizzaDirector
    {
        private IPizzaBuilder _builder;

        public PizzaDirector(IPizzaBuilder builder)
        {
            _builder = builder;
        }
        public void ConstructPizza()
        {
            _builder.buildDough();
            _builder.buildSauce();
            _builder.buildTopping();
        }
    }
}
