using System;
using System.Linq;
using System.Reflection;

namespace Drv.Util
{
    public class cReflector
    {
        public static bool SetField<T>(string pFieldName, object pObject, object pValue)
        {
            try
            {
                Type fieldsType = typeof(T);
                FieldInfo[] fields = fieldsType.GetFields();

                if (fields.Any(p => p.Name == pFieldName))
                {
                    FieldInfo field = fields.FirstOrDefault(p => p.Name == pFieldName);
                    field.SetValue(pObject, pValue);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool GetField<T>(string pFieldName, object pObject,ref object pValue)
        {
            try
            {
                Type fieldsType = typeof(T);
                FieldInfo[] fields = fieldsType.GetFields();

                if (fields.Any(p => p.Name == pFieldName))
                {
                    FieldInfo field = fields.FirstOrDefault(p => p.Name == pFieldName);
                    pValue = field.GetValue(pObject);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool SetProperty<T>(string pFieldName, object pObject, object pValue)
        {
            try
            {
                Type fieldsType = typeof(T);
                PropertyInfo[] Properties = fieldsType.GetProperties();

                if (Properties.Any(p => p.Name == pFieldName))
                {
                    PropertyInfo Property = Properties.FirstOrDefault(p => p.Name == pFieldName);
                    Property.SetValue(pObject, pValue);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool GetProperty<T>(string pFieldName, object pObject, ref object pValue)
        {
            try
            {
                Type fieldsType = typeof(T);
                PropertyInfo[] Properties = fieldsType.GetProperties();

                if (Properties.Any(p => p.Name == pFieldName))
                {
                    PropertyInfo Property = Properties.FirstOrDefault(p => p.Name == pFieldName);
                    pValue = Property.GetValue(pObject);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static void ClassFieldCopy<T> (T pSource, T pDestination)
        {
            Type type = typeof(T);
            FieldInfo[] fields = type.GetFields();

            foreach (FieldInfo f in fields)
            {
                object value = f.GetValue(pSource);
                f.SetValue(pDestination, value);
            }
        }

        public static void ClassPropertyCopy<T> (T pSource, T pDestination)
        {
            Type type = typeof(T);
            
            PropertyInfo[] propery = type.GetProperties();

            foreach (PropertyInfo f in propery)
            {
                object value = f.GetValue(pSource);
                f.SetValue(pDestination, value);
            }
        }
    }
}
