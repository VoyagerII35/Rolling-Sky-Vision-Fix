using UnityEngine;

/// <summary>
/// Controls obstacle animation playback based on ball distance and level speed.
/// Bridges the gap between distance-based math animations (classic 1.4.7.1)
/// and animation clip-based obstacles (Tetris update and later).
/// 
/// Attach to obstacle prefabs that use Unity Animation components.
/// Configure activationDistance/deactivationDistance to control when the
/// animation plays relative to the ball's position.
/// </summary>
[RequireComponent(typeof(Animation))]
public class ObstacleAnimationController : MonoBehaviour
{
	#region Distance Configuration

	[Header("Distance Activation")]
	[Tooltip("Animation starts playing when ball is within this distance (in rows/units ahead)")]
	public float activationDistance = 15f;

	[Tooltip("Animation stops playing when ball passes this distance (negative = behind ball)")]
	public float deactivationDistance = -2f;

	[Tooltip("Enable distance-based activation. If false, animation plays continuously once started.")]
	public bool useDistanceActivation = true;

	#endregion

	#region Speed Configuration

	[Header("Speed Synchronization")]
	[Tooltip("The level velocity this animation was originally designed/tuned for")]
	public float baseVelocity = 1f;

	[Tooltip("Enable automatic speed sync with LevelDesigner.GetVelocity()")]
	public bool syncWithLevelSpeed = true;

	[Tooltip("Minimum speed multiplier (prevents animations from freezing at low speeds)")]
	public float minSpeedMultiplier = 0.1f;

	[Tooltip("Maximum speed multiplier (prevents animations from playing too fast)")]
	public float maxSpeedMultiplier = 4f;

	#endregion

	#region Animation Configuration

	[Header("Animation Settings")]
	[Tooltip("Name of the animation clip to play. Leave empty to use the Animation component's default clip.")]
	public string clipName = "";

	[Tooltip("Animation wrap mode")]
	public WrapMode wrapMode = WrapMode.Once;

	[Tooltip("Reset animation time to 0 when re-activated by distance")]
	public bool resetOnReactivate = true;

	[Tooltip("If true, the controller handles Play/Stop. If false, it only controls speed (let TileAnimator trigger playback).")]
	public bool autonomousMode = true;

	#endregion

	private Animation animation;
	private Animator animator;
	private bool isPlaying = false;
	private bool isPaused = false;
	private float currentSpeedMultiplier = 1f;

	void Awake()
	{
		animation = GetComponent<Animation>();
		animator = GetComponent<Animator>();

		if (string.IsNullOrEmpty(clipName) && animation != null && animation.clip != null)
		{
			clipName = animation.clip.name;
		}

		if (animation != null && !string.IsNullOrEmpty(clipName))
		{
			animation[clipName].wrapMode = wrapMode;
		}
	}

	void Update()
	{
		// Don't update if game hasn't started or is over
		if (!GameManager.GameStarted || GameManager.GameOver)
		{
			if (isPlaying && autonomousMode) StopAnimation();
			return;
		}

		// Handle pause state
		if (GameManager.GamePaused)
		{
			if (!isPaused && isPlaying) PauseAnimation();
			return;
		}

		// Resume from pause
		if (isPaused && isPlaying) ResumeAnimation();

		float distanceToBall = CalculateDistanceToBall();

		// Distance-based activation (only in autonomous mode)
		if (autonomousMode && useDistanceActivation)
		{
			bool shouldPlay = distanceToBall <= activationDistance &&
				distanceToBall >= deactivationDistance;

			if (shouldPlay && !isPlaying)
			{
				PlayAnimation();
			}
			else if (!shouldPlay && isPlaying)
			{
				StopAnimation();
			}
		}

		// Update speed if playing and syncing
		if (isPlaying && syncWithLevelSpeed)
		{
			UpdateAnimationSpeed();
		}
	}

	private float CalculateDistanceToBall()
	{
		if (GameManager.theBall == null || GameManager.theBall.transform == null)
		{
			return float.MaxValue;
		}

		// Matches TileAnimator's distance calculation: RowPos - BallPos.y
		return transform.position.y - GameManager.BallPosition.y;
	}

	private void PlayAnimation()
	{
		if (string.IsNullOrEmpty(clipName)) return;

		isPlaying = true;
		isPaused = false;

		if (animation != null)
		{
			if (resetOnReactivate)
			{
				animation[clipName].time = 0f;
			}
			animation.Play(clipName);
		}

		if (animator != null)
		{
			animator.enabled = true;
			animator.speed = currentSpeedMultiplier;
		}

		UpdateAnimationSpeed();
	}

	private void StopAnimation()
	{
		if (string.IsNullOrEmpty(clipName)) return;

		isPlaying = false;
		isPaused = false;

		if (animation != null)
		{
			animation.Stop(clipName);
			if (resetOnReactivate)
			{
				animation[clipName].time = 0f;
			}
		}

		if (animator != null)
		{
			animator.enabled = false;
		}
	}

	private void PauseAnimation()
	{
		isPaused = true;

		if (animation != null && !string.IsNullOrEmpty(clipName))
		{
			animation[clipName].speed = 0f;
		}
		if (animator != null)
		{
			animator.speed = 0f;
		}
	}

	private void ResumeAnimation()
	{
		isPaused = false;

		if (animation != null && !string.IsNullOrEmpty(clipName))
		{
			animation[clipName].speed = currentSpeedMultiplier;
		}
		if (animator != null)
		{
			animator.speed = currentSpeedMultiplier;
		}
	}

	private void UpdateAnimationSpeed()
	{
		if (string.IsNullOrEmpty(clipName)) return;

		float currentVelocity = GetLevelVelocity();

		if (baseVelocity > 0f)
		{
			currentSpeedMultiplier = currentVelocity / baseVelocity;
		}

		currentSpeedMultiplier = Mathf.Clamp(currentSpeedMultiplier, minSpeedMultiplier, maxSpeedMultiplier);

		if (animation != null && animation.IsPlaying(clipName))
		{
			animation[clipName].speed = currentSpeedMultiplier;
		}
		if (animator != null && animator.enabled)
		{
			animator.speed = currentSpeedMultiplier;
		}
	}

	private float GetLevelVelocity()
	{
		try
		{
			return LevelDesigner.GetVelocity(GameManager.BallRowNum);
		}
		catch (System.Exception)
		{
			Debug.LogWarning("[ObstacleAnimationController] Could not get level velocity. Using default speed.");
			return 1f;
		}
	}

	#region Public API

	/// <summary>Force the animation to play regardless of distance settings.</summary>
	public void ForcePlay() { PlayAnimation(); }

	/// <summary>Force the animation to stop regardless of distance settings.</summary>
	public void ForceStop() { StopAnimation(); }

	/// <summary>Manually set the animation speed multiplier.</summary>
	public void SetSpeedMultiplier(float multiplier)
	{
		currentSpeedMultiplier = Mathf.Clamp(multiplier, minSpeedMultiplier, maxSpeedMultiplier);

		if (animation != null && !string.IsNullOrEmpty(clipName) && animation.IsPlaying(clipName))
		{
			animation[clipName].speed = currentSpeedMultiplier;
		}
		if (animator != null && animator.enabled)
		{
			animator.speed = currentSpeedMultiplier;
		}
	}

	public float GetCurrentSpeedMultiplier() { return currentSpeedMultiplier; }
	public bool IsPlaying() { return isPlaying; }
	public bool IsPaused() { return isPaused; }
	public float GetDistanceToBall() { return CalculateDistanceToBall(); }

	#endregion

	void OnDisable()
	{
		if (isPlaying && autonomousMode) StopAnimation();
	}
}