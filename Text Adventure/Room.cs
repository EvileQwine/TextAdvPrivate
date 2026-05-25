using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure
{
    public class Room
    {
        string _roomName;
        string _roomInformation;
        string _roomOptions;
        int _traps;
        bool _explored = false;
        List<Tuple<RoomContents, int>> _contents = new List<Tuple<RoomContents, int>>();
        List<Tuple<Choices, int>> _options = new List<Tuple<Choices, int>>();
        public Room(string roomName, string roomInformation, string roomOptions, int traps)
        {
            _roomName = roomName;
            _roomInformation = roomInformation;
            _roomOptions = roomOptions;
            _traps = traps;
        }
        public bool Explored
        {
            get
            {
                return _explored;
            }
            set
            {
                _explored = value;
            }
        }
        public List<Tuple<RoomContents, int>> GetItem()
        {
            return _contents;
        } 
        public void SetItem(int i, Tuple<RoomContents, int> newItem)
        {
            _contents[i] = newItem;
        }
        public void AddItem(Tuple<RoomContents, int> newItem)
        {
            _contents.Add(newItem);
        }
        public void AddOption(Tuple<Choices, int> option)
        {
            _options.Add(option);
        }
        public List<Tuple<Choices, int>> GetOptions()
        {
            return _options;
        }
        public Tuple<Choices, int> GetOneOption(int i)
        {
            return _options[i];
        }
        public void RemoveItem(int i)
        {
            _contents.RemoveAt(i);
        }
        public string GetName()
        {
            return _roomName;
        }
        public string GetInformation()
        {
            return _roomInformation;
        }
        public string GetPrettyOptions()
        {
            return _roomOptions;
        }
        public int Traps
        {
            get
            {
                return _traps;
            }
            set
            {
                _traps = value;
            }
        }
        public bool HasEnemy()
        {
            for (int i = 0; i < _contents.Count; i++)
            {
                if (_contents[i].Item1 == RoomContents.Enemy)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
