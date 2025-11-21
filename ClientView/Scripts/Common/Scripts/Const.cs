using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Godot;
using Godot.Collections;

namespace SecuredSpace.UnityExtend
{
    public class Const
    {
        public static float ResizeResourceConst = 0.007f;
        public static float MaxUnityFloatValue = 549263.7f;
        public static float impactScaler = 1000f;

        private static Random randomStorage = new Random();
        public static float random{
            get{
                return randomStorage.Next();
            }
        }
        
        public static double randomD{
            get{
                return randomStorage.Next();
            }
        }
    }
}
