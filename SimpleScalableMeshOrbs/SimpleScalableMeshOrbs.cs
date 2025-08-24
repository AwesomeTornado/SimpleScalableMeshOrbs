using FrooxEngine;
using HarmonyLib;
using ResoniteModLoader;
using Elements.Core;
using Renderite.Shared;

namespace SimpleScalableMeshOrbs;

public class SimpleScalableMeshOrbs : ResoniteMod {
	internal const string VERSION_CONSTANT = "1.0.0"; //Changing the version here updates it in all locations needed
	public override string Name => "SimpleScalableMeshOrbs";
	public override string Author => "__Choco__";
	public override string Version => VERSION_CONSTANT;
	public override string Link => "https://github.com/AwesomeTornado/SimpleScalableMeshOrbs/";

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<bool> ModEnabled = new ModConfigurationKey<bool>("Enabled", "Enables and disables the mod.", () => true);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<bool> ShouldAddSpinner = new ModConfigurationKey<bool>("Add Spinner", "Adds a spinner to all mesh orbs", () => false);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<bool> ShouldBeScalable = new ModConfigurationKey<bool>("Allow Scaling", "Allows mesh orbs to be scaled.", () => true);

	private static ModConfiguration Config;

	public override void OnEngineInit() {
		Config = GetConfiguration();
		Harmony harmony = new Harmony("com.__Choco__.SimpleScalableMeshOrbs");
		Msg("SimpleScalableMeshOrbs Loaded!");
		harmony.PatchAll();
	}

	[HarmonyPatch(typeof(MeshOrb), "ConstructMaterialOrb")]
	class OverrideMeshOrbCreation {
		static bool Prefix(Slot slot, IAssetProvider<Mesh> mesh) {
			if (!Config.GetValue(ModEnabled))
				return true;
			World world = slot.World;
			IcoSphereMesh sphereMesh = world.GetSharedComponentOrCreate("MeshOrb_Sphere", delegate (IcoSphereMesh sphere) {
				sphere.Radius.Value = 0.05f;
				sphere.Subdivisions.Value = 2;
			}, 0, false, false, null);
			PBS_RimMetallic sphereMaterial = world.GetSharedComponentOrCreate("MeshOrb_SphereMat", delegate (PBS_RimMetallic mat) {
				mat.Transparent.Value = true;
				mat.RimColor.Value = colorX.Green;
				mat.AlbedoColor.Value = new colorX(0.2f, 0.2f, ColorProfile.sRGB);
				mat.Metallic.Value = 0.1f;
				mat.Smoothness.Value = 0.8f;
			}, 0, false, false, null);
			WireframeMaterial wireframeMaterial = world.GetSharedComponentOrCreate("MeshOrb_Wireframe", delegate (WireframeMaterial mat) {
				mat.ScreenSpace.Value = true;
				mat.UseFresnel.Value = true;
				mat.Thickness.Value = 2f;
				mat.FillColor.Value = colorX.Black;
				mat.FillFarColor.Value = new colorX(0f, 0.1f, 0f, 1f, ColorProfile.sRGB);
				mat.LineColor.Value = new colorX(0.5f, 1f, 0.5f, 1f, ColorProfile.sRGB);
				mat.LineFarColor.Value = new colorX(0.1f, 0.8f, 0.1f, 1f, ColorProfile.sRGB);
			}, 0, false, false, null);
			slot.AttachMesh(sphereMesh, sphereMaterial, 0);
			Slot slot2 = slot.AddSlot("MeshPreview", true);
			if (Config.GetValue(ShouldAddSpinner))
				slot2.AttachComponent<Spinner>(true, null).Speed = new float3(0f, 90f, 0f);
			Slot slot3 = slot2.AddSlot("Holder", true);
			slot3.AttachMesh(mesh, wireframeMaterial, 0);
			BoundingSphere bounds = BoundingSphere.FromBoundingBox(mesh.Asset.Bounds);
			float scaleRatio = 1f / bounds.radius * 0.05f;
			float3 @float = float3.One;
			slot3.LocalScale = (@float) * scaleRatio;
			@float = -(bounds.center);
			slot3.LocalPosition = (@float) * scaleRatio;
			slot.AttachComponent<AssetProxy<Mesh>>(true, null).AssetReference.Target = mesh;
			slot.AttachComponent<ReferenceProxy>(true, null).Reference.Target = mesh;
			var grabbable = slot.AttachComponent<Grabbable>(true, null);
			grabbable.ReparentOnRelease.Value = false;
			grabbable.Scalable.Value = Config.GetValue(ShouldBeScalable);
			slot.AttachComponent<Snapper>(true, null);
			slot.AttachComponent<SphereCollider>(true, null).Radius.Value = 0.05f;

			return false;
		}
	}
}
