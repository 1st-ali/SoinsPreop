using UnityEngine;

namespace SoinsPreop
{
    public static class Guard
    {
        public static bool Require(Object owner, Object value, string field)
        {
            if (value != null) return true;
            Debug.LogError("[Soins] Champ « " + field + " » vide sur l'objet « " + owner.name +
                           " » (" + owner.GetType().Name + ").", owner);
            return false;
        }

        public static bool RequireNotEmpty(Object owner, System.Array value, string field)
        {
            if (value != null && value.Length > 0) return true;
            Debug.LogError("[Soins] Liste « " + field + " » vide sur l'objet « " + owner.name +
                           " » (" + owner.GetType().Name + ").", owner);
            return false;
        }
    }
}
