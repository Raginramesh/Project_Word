using MoreMountains.Tools;
using UnityEngine;

namespace MoreMountains.TopDownEngine
{
	public enum MMCinemachineZoneEventTypes { Enter, Exit }

	public struct MMCinemachineZoneEvent
	{
		public MMCinemachineZoneEventTypes Type;
		public GameObject Zone;

		public MMCinemachineZoneEvent(MMCinemachineZoneEventTypes type, GameObject zone = null)
		{
			Type = type;
			Zone = zone;
		}

		static MMCinemachineZoneEvent e;
		public static void Trigger(MMCinemachineZoneEventTypes type, GameObject zone = null)
		{
			e.Type = type;
			e.Zone = zone;
			MMEventManager.TriggerEvent(e);
		}
	}
}
