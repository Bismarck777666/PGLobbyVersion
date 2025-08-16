using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GITProtocol
{
    public class GITMessage
    {
        public List<object> DataArray
        {
            get;
            private set;
        }
        public List<TypeCode> DataTypes
        {
            get;
            private set;
        }
        public int DataNum
        {
            get
            {
                return DataArray.Count;
            }
        }

        public MsgCodes MsgCode
        {
            get;
            private set;
        }

        public GITMessage(MsgCodes msgCode)
        {
            this.MsgCode    = msgCode;
            this.DataArray  = new List<object>();
            this.DataTypes  = new List<TypeCode>();
        }

        public void Append(object value)
        {
            DataArray.Add(value);
            TypeCode tcode = Type.GetTypeCode(value.GetType());
            DataTypes.Add(tcode);
        }

        public void ClearData()
        {
            DataArray.Clear();
            DataTypes.Clear();
        }

        public object GetData(int i)
        {
            if (i >= this.DataNum)
            {
                throw (new Exception("index exceeds limit."));
            }
            return DataArray[i];
        }
        public object Pop()
        {
            if (this.DataNum == 0)
                throw new Exception("There are no data to pop");

            object obj = GetDataObject(0);

            DataArray.RemoveAt(0);
            DataTypes.RemoveAt(0);
            return obj;
        }

        protected object GetDataObject(int index)
        {
            object obj = (object)DataArray[index];
            if (DataTypes[index] == TypeCode.Byte)
                obj = Convert.ToByte(obj);
            else if (DataTypes[index] == TypeCode.UInt16)
                obj = Convert.ToUInt16(obj);
            else if (DataTypes[index] == TypeCode.Int64)
                obj = Convert.ToInt64(obj);

            return obj;
        }
        public object Pop(int i)
        {
            if (i >= this.DataNum)
            {
                throw new Exception("index exceeds limit.");
            }

            object obj = GetDataObject(i);
            DataArray.RemoveAt(i);
            DataTypes.RemoveAt(i);
            return obj;
        }
        public object PopLast()
        {
            int i = this.DataNum - 1;
            return Pop(i);
        }
        public void ResetData()
        {
            DataArray.Clear();
        }
    }
    public enum GAMEID : int
    {
        None                = -1,
        Lobby               = 0,
        CaishenWins         = 71,
        AsgardianRising     = 1340277,
    }

    public enum MsgCodes : ushort
    {
        HEARTBEAT                   = 0,
        ENTERGAME                   = 1,
        GETGAMENAME                 = 2,
        GETGAMERESOURCE             = 3,
        SPIN                        = 4,
        GETHISTORYSUMMARY           = 5,
        GETHISTORYITEMS             = 6,
        GETGAMERULE                 = 7,
        GETGAMEWALLET               = 8,
        GETWEBLOBBYGET              = 9,
        GETINITTOURNAMENTS          = 10,
        SELECTCHARACTER             = 11,
        UPDATEGAMEINFO              = 12,   
        NOTENOUGHBALANCE            = 13,
    }

}

