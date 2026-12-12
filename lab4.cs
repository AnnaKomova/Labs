using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Strategy
            Sorter sorter = new Sorter();

            sorter.SetStrategy(new BubbleSprtStrategy());
            int[] array1 = { 1, 6, 4, 2, 5, 3 };
            sorter.SortArray(array1);

            sorter.SetStrategy(new QuickSprtStrategy());
            int[] array2 = { 1, 6, 4, 2, 5, 3 };
            sorter.SortArray(array2);

            // Resposibility chain
            IHandler handlerA = new ConcertHandlerA();
            IHandler handlerB = new ConcertHandlerB();

            handlerA.setNextHandler(handlerB);

            Request requestA = new Request(RequestType.TYPE_A);
            Request requestB = new Request(RequestType.TYPE_B);

            handlerA.handleRequest(requestA);
            handlerA.handleRequest(requestB);

            // Iterator
            int[] array3 = { 10, 20, 30 };
            IIterator<int> iterator = new ArrayIterator<int>(array3);
            while (iterator.HasNext())
            {
                Console.WriteLine(iterator.Next());
            }
        }
    }

    // Strategy

    public interface ISortingStrategy
    {
        void Sort(int[] array);
    }

    public class BubbleSprtStrategy : ISortingStrategy
    {
        public void Sort(int[] array)
        {
            Console.WriteLine("Buuble Sort");
        }
    }
    public class QuickSprtStrategy : ISortingStrategy
    {
        public void Sort(int[] array)
        {
            Console.WriteLine("Quick sort");
        }
    }

    public class Sorter
    {
        private ISortingStrategy _strategy;
        public void SetStrategy(ISortingStrategy strategy)
        {
            _strategy = strategy;
        }
        public void SortArray(int[] array)
        {
            _strategy.Sort(array);
        }
    }


    // Responsibility chain
    public interface IHandler
    {
        void handleRequest(Request request);
        void setNextHandler(IHandler nextHandler);
    }

    public enum RequestType { TYPE_A,  TYPE_B }

    public class Request
    {
        private RequestType _type;
        public RequestType Type => _type;
        public Request(RequestType tyoe)
        {
            _type = tyoe;
        }
    }

    public class ConcertHandlerA : IHandler
    {
        private IHandler _nexthandler;

        public void handleRequest(Request request)
        {
            if (request.Type == RequestType.TYPE_A)
            {
                Console.WriteLine("ConcertHandlerA");
            }
            else if (_nexthandler != null) _nexthandler.handleRequest(request);
        }

        public void setNextHandler(IHandler nextHandler)
        {
            _nexthandler = nextHandler;
        }
    }
    public class ConcertHandlerB : IHandler
    {
        private IHandler _nexthandler;

        public void handleRequest(Request request)
        {
            if (request.Type == RequestType.TYPE_B)
            {
                Console.WriteLine("ConcertHandlerB");
            }
            else if (_nexthandler != null) _nexthandler.handleRequest(request);
        }

        public void setNextHandler(IHandler nextHandler)
        {
            _nexthandler = nextHandler;
        }
    }

    // Iterator
    public interface IIterator<T>
    {
        bool HasNext();
        T Next();
    }

    public class ArrayIterator<T> : IIterator<T>
    {
        private T[] _items;
        private int _position;

        public ArrayIterator(T[] items)
        {
            _items = items;
            _position = 0;
        }

        public bool HasNext()
        {
            return _position < _items.Length;
        }

        public T Next()
        {
            if (HasNext())
            {
                return this._items[_position++];
            }
            throw new ArgumentOutOfRangeException();
        }
    }
}
