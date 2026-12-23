using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Global manager that handles pausing and resuming of all obstacle animations.
/// Works with ObstacleAnimationController components and legacy Animation components.
/// 
/// Attach to a persistent GameObject (e.g., the GameManager object) or it will
/// auto-create itself as a DontDestroyOnLoad singleton.
/// </summary>
public class ObstacleAnimationPauseManager : MonoBehaviour
{
	[Header("Configuration")]
	[Tooltip("Automatically find and register all ObstacleAnimationController components in the scene")]
	public bool autoRegisterControllers = true;

	[Tooltip("Also pause legacy Animation components that don't use ObstacleAnimationController")]
	public bool pauseLegacyAnimations = true;

	[Tooltip("How often to check for pause state changes (seconds)")]
	public float checkInterval = 0.05f;

	[Tooltip("Rescan for new controllers periodically (handles dynamically spawned obstacles)")]
	public bool periodicRescan = true;

	[Tooltip("Interval for periodic rescan (seconds)")]
	public float rescanInterval = 2f;

	private static ObstacleAnimationPauseManager _instance;
	private List<ObstacleAnimationController> controllers = new List<ObstacleAnimationController>();
	private List<Animation> legacyAnimations = new List<Animation>();
	private float lastCheckTime = 0f;
	private float lastRescanTime = 0f;
	private bool wasPaused = false;

	public static ObstacleAnimationPauseManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = FindObjectOfType<ObstacleAnimationPauseManager>();

				if (_instance == null)
				{
					GameObject go = new GameObject("ObstacleAnimationPauseManager");
					_instance = go.AddComponent<ObstacleAnimationPauseManager>();
					DontDestroyOnLoad(go);
					Debug.Log("[ObstacleAnimationPauseManager] Auto-created singleton instance.");
				}
			}
			return _instance;
		}
	}

	void Awake()
	{
		if (_instance != null && _instance != this)
		{
			Destroy(gameObject);
			return;
		}

		_instance = this;

		if (autoRegisterControllers)
		{
			ScanAndRegister();
		}
	}

	void Update()
	{
		if (Time.time - lastCheckTime < checkInterval) return;
		lastCheckTime = Time.time;

		bool isPaused = GameManager.GamePaused;

		if (isPaused != wasPaused)
		{
			wasPaused = isPaused;

			if (isPaused)
			{
				PauseAll();
			}
			else
			{
				ResumeAll();
			}
		}

		// Periodic rescan for dynamically spawned obstacles
		if (autoRegisterControllers && periodicRescan && GameManager.GameStarted)
		{
			if (Time.time - lastRescanTime > rescanInterval)
			{
				lastRescanTime = Time.time;
				ScanAndRegister();
			}
		}
	}

	private void ScanAndRegister()
	{
		controllers.Clear();
		legacyAnimations.Clear();

		ObstacleAnimationController[] foundControllers = FindObjectsOfType<ObstacleAnimationController>();
		foreach (var controller in foundControllers)
		{
			if (controller != null)
			{
				controllers.Add(controller);
			}
		}

		if (pauseLegacyAnimations)
		{
			Animation[] foundAnimations = FindObjectsOfType<Animation>();
			foreach (var anim in foundAnimations)
			{
				// Skip animations that already have a controller (they handle their own pause)
				if (anim != null && anim.GetComponent<ObstacleAnimationController>() == null)
				{
					legacyAnimations.Add(anim);
				}
			}
		}

		Debug.Log(string.Format("[ObstacleAnimationPauseManager] Registered {0} controllers, {1} legacy animations.",
			controllers.Count, legacyAnimations.Count));
	}

	public void RegisterController(ObstacleAnimationController controller)
	{
		if (controller != null && !controllers.Contains(controller))
		{
			controllers.Add(controller);
		}
	}

	public void UnregisterController(ObstacleAnimationController controller)
	{
		if (controller != null)
		{
			controllers.Remove(controller);
		}
	}

	/// <summary>Pause all registered obstacle animations.</summary>
	public void PauseAll()
	{
		// Pause all registered controllers
		for (int i = controllers.Count - 1; i >= 0; i--)
		{
			if (controllers[i] != null)
			{
				if (controllers[i].IsPlaying())
				{
					controllers[i].SetSpeedMultiplier(0f);
				}
			}
			else
			{
				controllers.RemoveAt(i);
			}
		}

		// Pause legacy animations
		if (pauseLegacyAnimations)
		{
			foreach (var anim in legacyAnimations)
			{
				if (anim != null && anim.isPlaying)
				{
					foreach (AnimationState state in anim)
					{
						state.speed = 0f;
					}
				}
			}
		}
	}

	/// <summary>Resume all registered obstacle animations.</summary>
	public void ResumeAll()
	{
		// Resume controllers (they will recalculate speed based on level velocity on next Update)
		for (int i = controllers.Count - 1; i >= 0; i--)
		{
			if (controllers[i] != null)
			{
				controllers[i].SetSpeedMultiplier(1f);
			}
			else
			{
				controllers.RemoveAt(i);
			}
		}

		// Resume legacy animations
		if (pauseLegacyAnimations)
		{
			foreach (var anim in legacyAnimations)
			{
				if (anim != null && anim.isPlaying)
				{
					foreach (AnimationState state in anim)
					{
						state.speed = 1f;
					}
				}
			}
		}
	}

	/// <summary>Pause a specific controller.</summary>
	public void PauseSpecific(ObstacleAnimationController controller)
	{
		if (controller != null && controller.IsPlaying())
		{
			controller.SetSpeedMultiplier(0f);
		}
	}

	/// <summary>Resume a specific controller.</summary>
	public void ResumeSpecific(ObstacleAnimationController controller)
	{
		if (controller != null)
		{
			controller.SetSpeedMultiplier(1f);
		}
	}

	/// <summary>Static convenience method to pause all animations from anywhere.</summary>
	public static void PauseAllAnimations()
	{
		if (Instance != null) Instance.PauseAll();
	}

	/// <summary>Static convenience method to resume all animations from anywhere.</summary>
	public static void ResumeAllAnimations()
	{
		if (Instance != null) Instance.ResumeAll();
	}

	public int GetControllerCount() { return controllers.Count; }
	public int GetLegacyAnimationCount() { return legacyAnimations.Count; }

	void OnApplicationQuit()
	{
		_instance = null;
	}
}