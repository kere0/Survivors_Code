// using System;
// using UnityEngine;
// using System.Collections.Generic;
// using System.Linq;
//
// namespace TopsonGames.MeshAnimationSystem
// {
//     [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
//     public class MeshAnimator : MonoBehaviour
//     {
//         [System.Serializable]
//         public class LODLevel
//         {
//             public List<MeshAnimation> animations = new List<MeshAnimation>();
//         }
//
//         [Tooltip("The MeshFilter whose mesh is updated internally.")]
//         public MeshFilter targetMeshFilter;
//
//         [Tooltip("LOD levels (0 = highest quality)")]
//         public List<LODLevel> lodLevels = new List<LODLevel>();
//
//         [Header("Playback")]
//         [Tooltip("Automatically plays a clip at startup.")]
//         public bool playAutomatically = true;
//         [Tooltip("Optional: Name of the clip to be started automatically (otherwise first clip in LOD0).")]
//         public MeshAnimation autoPlayClip = null;
//
//         [Header("Debug / Compatibility")]
//         [Tooltip("Additional multiplier on the bakedScale stored in the asset. For newly baked clips = leave 1.")]
//         public float boneScale = 1f;
//
//         // Runtime
//         private MeshRenderer meshRenderer;
//         private List<Dictionary<string, MeshAnimation>> lodAnimationDicts;
//
//         public Material CharacterMaterial { get; private set; }
//         public bool IsVisible { get; private set; }
//         public Matrix4x4 LocalToWorldMatrix { get; private set; }
//         public Mesh CurrentMesh { get; private set; }
//
//         private MeshAnimation currentClip;
//         private int currentFrame;
//         private float frameTimer;
//         private bool isPlaying;
//
//         private Dictionary<string, BoneAnimation> currentBoneAnims;
//         private Dictionary<string, BoneAnimation> currentBoneAnimsNormalized;
//         private HashSet<string> warnedBoneNames = new HashSet<string>();
//
//         void Awake()
//         {
//             if (targetMeshFilter == null) targetMeshFilter = GetComponent<MeshFilter>();
//             meshRenderer = GetComponent<MeshRenderer>();
//             CharacterMaterial = meshRenderer.sharedMaterial;
//
//             lodAnimationDicts = new List<Dictionary<string, MeshAnimation>>();
//             foreach (var level in lodLevels)
//             {
//                 var list = (level?.animations) ?? new List<MeshAnimation>();
//                 var dict = list.Where(a => a != null)
//                                .GroupBy(a => a.clipName)
//                                .ToDictionary(g => g.Key, g => g.First());
//                 lodAnimationDicts.Add(dict);
//             }
//         }
//
//         private void OnEnable()
//         {
//             IsVisible = true;
//         }
//         void OnDisable()
//         {
//             IsVisible = false;
//         }
//         void Start()
//         {
//             meshRenderer.enabled = false;
//
//             if (MeshInstancingManager.Instance != null)
//                 MeshInstancingManager.Instance.RegisterAnimator(this);
//
//             if (playAutomatically && lodAnimationDicts.Count > 0)
//             {
//                 if (autoPlayClip == null && lodAnimationDicts[0].Count > 0)
//                     autoPlayClip = lodAnimationDicts[0].Values.FirstOrDefault();
//                 if (autoPlayClip != null) Play(autoPlayClip);
//             }
//         }
//
//         void OnDestroy()
//         {
//             if (MeshInstancingManager.Instance != null)
//                 MeshInstancingManager.Instance.UnregisterAnimator(this);
//         }
//         public void SetActiveForInstancing(bool isActive)
//         {
//             IsVisible = isActive;
//         }
//         public void SetInActive()
//         {
//             IsVisible = false;
//         }
//         public void SetActive()
//         {
//             IsVisible = true;
//         }
//         void OnBecameVisible() { IsVisible = true; }
//         void OnBecameInvisible() { IsVisible = false; }
//
//         void Update()
//         {
//             LocalToWorldMatrix = transform.localToWorldMatrix;
//
//             if (!isPlaying || currentClip == null || currentClip.frames == null || currentClip.frames.Length == 0)
//                 return;
//
//             frameTimer += Time.deltaTime;
//             float frameDuration = 1.0f / Mathf.Max(1e-5f, currentClip.frameRate);
//
//             while (frameTimer >= frameDuration)
//             {
//                 frameTimer -= frameDuration;
//                 int prevFrame = currentFrame;
//
//                 currentFrame++;
//
//                 if (currentFrame >= currentClip.frames.Length)
//                 {
//                     if (currentClip.isLooping)
//                     {
//                         currentFrame = 0;
//                         CheckForEvents(prevFrame, currentClip.frames.Length - 1);
//                         CheckForEvents(-1, currentFrame);
//                     }
//                     else
//                     {
//                         currentFrame = currentClip.frames.Length - 1;
//                         CheckForEvents(prevFrame, currentFrame);
//                         Stop();
//                         return;
//                     }
//                 }
//                 else
//                 {
//                     CheckForEvents(prevFrame, currentFrame);
//                 }
//             }
//
//             if (isPlaying)
//             {
//                 CurrentMesh = currentClip.frames[currentFrame];
//                 if (targetMeshFilter != null)
//                     targetMeshFilter.sharedMesh = CurrentMesh;
//             }
//         }
//
//         public Mesh GetMeshForLOD(int lodIndex)
//         {
//             if (currentClip == null || lodIndex < 0 || lodIndex >= lodAnimationDicts.Count) return null;
//             var lodDict = lodAnimationDicts[lodIndex];
//             if (lodDict != null && lodDict.TryGetValue(currentClip.clipName, out var lodClip) && lodClip != null && lodClip.frames != null && lodClip.frames.Length > 0)
//             {
//                 int i = Mathf.Clamp(currentFrame, 0, lodClip.frames.Length - 1);
//                 return lodClip.frames[i];
//             }
//             return null;
//         }
//
//         public bool GetBoneTransform(string boneName, out Vector3 position, out Quaternion rotation)
//         {
//             position = Vector3.zero;
//             rotation = Quaternion.identity;
//
//             if (!isPlaying || currentBoneAnims == null)
//                 return false;
//
//             if (!string.IsNullOrEmpty(boneName) && currentBoneAnims.TryGetValue(boneName, out var ba))
//                 return ReadBoneFrame(ba, out position, out rotation);
//
//             string norm = NormalizeBoneKey(boneName);
//             if (currentBoneAnimsNormalized != null && currentBoneAnimsNormalized.TryGetValue(norm, out ba))
//                 return ReadBoneFrame(ba, out position, out rotation);
//
//             if (!string.IsNullOrEmpty(boneName) && !warnedBoneNames.Contains(boneName))
//             {
//                 warnedBoneNames.Add(boneName);
//                 var keys = string.Join(", ", currentBoneAnims.Keys);
//                 Debug.LogWarning($"MeshAnimator: Bone '{boneName}' not found. Available bones: {keys}", this);
//             }
//             return false;
//         }
//
//         private bool ReadBoneFrame(BoneAnimation boneAnim, out Vector3 pos, out Quaternion rot)
//         {
//             int idx = Mathf.Clamp(currentFrame, 0, boneAnim.frames.Length - 1);
//             var f = boneAnim.frames[idx];
//
//             float scale = (currentClip != null ? currentClip.bakedScale : 1f) * Mathf.Max(1e-6f, boneScale);
//
//             pos = transform.TransformPoint(f.position * scale);
//             rot = transform.rotation * f.rotation;
//             return true;
//         }
//
//         public void Play(string clipName)
//         {
//             if (lodAnimationDicts.Count == 0) return;
//             if (lodAnimationDicts[0].TryGetValue(clipName, out MeshAnimation clip))
//                 Play(clip);
//             else
//                 Debug.LogWarning($"MeshAnimator: Clip '{clipName}' not found.");
//         }
//
//         public void Play(MeshAnimation clip)
//         {
//             if (clip == null || (clip == currentClip && isPlaying)) return;
//
//             currentClip = clip;
//             currentFrame = 0;
//             frameTimer = 0f;
//             isPlaying = true;
//             
//             if (currentBoneAnims == null) currentBoneAnims = new Dictionary<string, BoneAnimation>();
//             else currentBoneAnims.Clear();
//             if (currentBoneAnimsNormalized == null) currentBoneAnimsNormalized = new Dictionary<string, BoneAnimation>();
//             else currentBoneAnimsNormalized.Clear();
//             // currentBoneAnims = new Dictionary<string, BoneAnimation>();
//             // currentBoneAnimsNormalized = new Dictionary<string, BoneAnimation>();
//
//             if (currentClip.boneAnimations != null)
//             {
//                 foreach (var ba in currentClip.boneAnimations)
//                 {
//                     if (ba == null || string.IsNullOrEmpty(ba.boneName)) continue;
//                     currentBoneAnims[ba.boneName] = ba;
//
//                     string norm = NormalizeBoneKey(ba.boneName);
//                     if (!currentBoneAnimsNormalized.ContainsKey(norm))
//                         currentBoneAnimsNormalized.Add(norm, ba);
//                 }
//             }
//
//             warnedBoneNames.Clear();
//             CheckForEvents(-1, 0);
//
//             if (currentClip.frames != null && currentClip.frames.Length > 0)
//             {
//                 CurrentMesh = currentClip.frames[0];
//                 if (targetMeshFilter != null) targetMeshFilter.sharedMesh = CurrentMesh;
//             }
//         }
//
//         public MeshAnimation GetCurrentAnimation() => currentClip;
//         public void Stop() { isPlaying = false; }
//
//         private void CheckForEvents(int prevFrame, int curFrame)
//         {
//             if (currentClip?.events == null) return;
//             foreach (var ev in currentClip.events)
//             {
//                 int eventFrame = (int)(ev.normalizedTime * (currentClip.frames.Length - 1));
//                 if (eventFrame > prevFrame && eventFrame <= curFrame)
//                     gameObject.SendMessage(ev.functionName, ev.intValue, SendMessageOptions.DontRequireReceiver);
//             }
//         }
//
//         private static string NormalizeBoneKey(string name)
//         {
//             if (string.IsNullOrEmpty(name)) return string.Empty;
//             string key = name.Trim().Replace("\\", "/");
//             if (key.Contains("/")) key = key.Substring(key.LastIndexOf('/') + 1);
//             if (key.Contains(":")) key = key.Substring(key.LastIndexOf(':') + 1);
//             return key;
//         }
//     }
// }