#if UNITY
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UTanksClient.Extensions
{
    public static class UnityMathEx
    {
        public static void ResetForces(this Rigidbody rigidbody)
        {
            rigidbody.angularVelocity = Vector3.zero;
            rigidbody.velocity = Vector3.zero;
            rigidbody.ResetInertiaTensor();
        }

        public static Vector3 SetEx(this Vector3 vector, float? newX = null, float? newY = null, float? newZ = null)
        {
            vector.Set(newX != null ? (float)newX : vector.x, newY != null ? (float)newY : vector.y, newZ != null ? (float)newZ : vector.z);
            return vector;
        }
    }

    public static class UnityObjectExtend
    {
        public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
        {
            return (T)gameObject.GetOrAddComponent(typeof(T));
        }
        public static Component GetOrAddComponent(this GameObject gameObject, Type typeComponent)
        {
            var getComp = gameObject.GetComponent(typeComponent);
            if (getComp == null)
            {
                getComp = gameObject.AddComponent(typeComponent);
            }
            return getComp;
        }

        public static T GetOrAddComponent<T>(this Component gameObject) where T : Component
        {
            return (T)gameObject.GetOrAddComponent(typeof(T));
        }
        public static Component GetOrAddComponent(this Component gameObject, Type typeComponent)
        {
            var getComp = gameObject.GetComponent(typeComponent);
            if (getComp == null)
            {
                getComp = gameObject.gameObject.AddComponent(typeComponent);
            }
            return getComp;
        }

        public static T GetOrAddComponent<T>(this MonoBehaviour gameObject) where T : Component
        {
            return (T)gameObject.GetOrAddComponent(typeof(T));
        }
        public static Component GetOrAddComponent(this MonoBehaviour gameObject, Type typeComponent)
        {
            var getComp = gameObject.GetComponent(typeComponent);
            if (getComp == null)
            {
                getComp = gameObject.gameObject.AddComponent(typeComponent);
            }
            return getComp;
        }
    }

    public class IText
    {
        private object OriginalText;
        private Type OriginalType;
        public IText(object TextObject)
        {
            this.TextObject = TextObject;
        }

        private static Dictionary<string, PropertyInfo> CachePropertyInfo = new Dictionary<string, PropertyInfo>();

        public object TextObject
        {
            get
            {
                return OriginalText;
            }
            set
            {
                OriginalText = value;
                OriginalType = OriginalText.GetType();
            }
        }

        public string text
        {
            get
            {
                return (string)CachedGetProperty("text").GetValue(this.TextObject);
            }
            set
            {
                CachedGetProperty("text").SetValue(this.TextObject, value);
            }
        }

        private PropertyInfo CachedGetProperty(string name)
        {
            PropertyInfo textProperty = null;
            if (!IText.CachePropertyInfo.TryGetValue(name + OriginalType.Name, out textProperty))
            {
                textProperty = OriginalType.GetProperty(name);
                IText.CachePropertyInfo[name + OriginalType.Name] = textProperty;
            }
            return textProperty;
        }
    }

    public static class AudioControl
    {
        public static AudioClip TrimAudioClip(AudioClip originalClip, float startPosSec, float lengthSec)
        {
            var originalClipSamples = new float[originalClip.samples];
            originalClip.GetData(originalClipSamples, 0);

            //converts startPosSec & takeAmountSec from seconds to sample amount
            int newStartPosSample = (int)(startPosSec * originalClip.frequency);
            int newLengthSecSample = (int)(lengthSec * originalClip.frequency);

            //gets the trimmed version of the orignalClipSamples
            var newClipSamples = originalClipSamples.Skip(newStartPosSample).Take(newLengthSecSample).ToArray();

            //generates a new empty clip and sets its data according to the newClipSamples
            AudioClip resClip = AudioClip.Create(originalClip.name, newClipSamples.Length, originalClip.channels, originalClip.frequency, false);
            resClip.SetData(newClipSamples, 0);

            return resClip;
        }

        public static AudioClip SnipAudioClip(AudioClip clipIn, int startSamples, int endSamples, bool loop)
        {
            int clipOutSamples;
            if (loop) { clipOutSamples = endSamples - startSamples; }
            else { clipOutSamples = startSamples; }


            AudioClip clipOut = AudioClip.Create("Trimmed " + clipIn.name, clipOutSamples, clipIn.channels, clipIn.frequency, false);
            float[] samplesToCopy = new float[clipOut.samples * clipOut.channels];

            int pointToGetData;

            if (loop) { pointToGetData = startSamples; }
            else { pointToGetData = 0; }
            clipIn.GetData(samplesToCopy, pointToGetData);
            clipOut.SetData(samplesToCopy, 0);

            return clipOut;
        }
    }

    public static class TextControl
    {
        public static string GetText(this TMP_Text text)
        {
            return text.text;
        }

        public static string GetText(this Text text)
        {
            return text.text;
        }

        public static void SetText(this TMP_Text text, string newText)
        {
            text.text = newText;
        }

        public static void SetText(this Text text, string newText)
        {
            text.text = newText;
        }


        public static IText GetAdapter(this TMP_Text text)
        {
            return new IText(text);
        }

        public static IText GetAdapter(this Text text)
        {
            return new IText(text);
        }
    }

    public abstract class ValueStorage : MonoBehaviour
    {
        private object _value;
        public object Value
        {
            get
            {
                this._value = ValueGetDecoration(this._value);
                return this._value;
            }
            set
            {
                this._value = value;
                ValueSetDecoration(this._value);
            }
        }

        public T GetValue<T>() => (T)this.Value;

        abstract protected object ValueGetDecoration(object presentedValue);
        abstract protected void ValueSetDecoration(object newValue);
    }

#if UNITY_EDITOR
    public static class EditorSFX
    {

        public static void PlayClip(AudioClip clip, int startSample = 0, bool loop = false)
        {
            Assembly unityEditorAssembly = typeof(AudioImporter).Assembly;

            Type audioUtilClass = unityEditorAssembly.GetType("UnityEditor.AudioUtil");
            MethodInfo method = audioUtilClass.GetMethod(
                "PlayPreviewClip",
                BindingFlags.Static | BindingFlags.Public,
                null,
                new Type[] { typeof(AudioClip), typeof(int), typeof(bool) },
                null
            );

            //Debug.Log(method);
            method.Invoke(
                null,
                new object[] { clip, startSample, loop }
            );
        }

        public static void StopAllClips()
        {
            Assembly unityEditorAssembly = typeof(AudioImporter).Assembly;

            Type audioUtilClass = unityEditorAssembly.GetType("UnityEditor.AudioUtil");
            MethodInfo method = audioUtilClass.GetMethod(
                "StopAllPreviewClips",
                BindingFlags.Static | BindingFlags.Public,
                null,
                new Type[] { },
                null
            );

            //Debug.Log(method);
            method.Invoke(
                null,
                new object[] { }
            );
        }
    }
#endif

    public static class ColorEx
    {
        public static Color ToColor(this Color color, int HexVal)
        {
            byte R = (byte)((HexVal >> 16) & 0xFF);
            byte G = (byte)((HexVal >> 8) & 0xFF);
            byte B = (byte)((HexVal) & 0xFF);
            return (Color)new Color32(R, G, B, 255);
        }

        public static Color ToColor(this Color color, long lHexVal)
        {
            var HexVal = Convert.ToInt32(lHexVal);
            byte R = (byte)((HexVal >> 16) & 0xFF);
            byte G = (byte)((HexVal >> 8) & 0xFF);
            byte B = (byte)((HexVal) & 0xFF);
            return (Color)new Color32(R, G, B, 255);
        }

        public static string ToHex(this Color color)
        {
            Color32 c = color;
            var hex = string.Format("{0:X2}{1:X2}{2:X2}{3:X2}", c.r, c.g, c.b, c.a);
            return hex;
        }

        public static Color ToColor(int HexVal)
        {
            byte R = (byte)((HexVal >> 16) & 0xFF);
            byte G = (byte)((HexVal >> 8) & 0xFF);
            byte B = (byte)((HexVal) & 0xFF);
            return (Color)new Color32(R, G, B, 255);
        }

        public static Color ToColor(long lHexVal)
        {
            var HexVal = Convert.ToInt32(lHexVal);
            byte R = (byte)((HexVal >> 16) & 0xFF);
            byte G = (byte)((HexVal >> 8) & 0xFF);
            byte B = (byte)((HexVal) & 0xFF);
            return new Color32(R, G, B, 255);
        }
    }

}
#endif