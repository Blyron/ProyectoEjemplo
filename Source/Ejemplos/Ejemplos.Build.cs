// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Ejemplos : ModuleRules
{
	public Ejemplos(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Ejemplos",
			"Ejemplos/Variant_Platforming",
			"Ejemplos/Variant_Platforming/Animation",
			"Ejemplos/Variant_Combat",
			"Ejemplos/Variant_Combat/AI",
			"Ejemplos/Variant_Combat/Animation",
			"Ejemplos/Variant_Combat/Gameplay",
			"Ejemplos/Variant_Combat/Interfaces",
			"Ejemplos/Variant_Combat/UI",
			"Ejemplos/Variant_SideScrolling",
			"Ejemplos/Variant_SideScrolling/AI",
			"Ejemplos/Variant_SideScrolling/Gameplay",
			"Ejemplos/Variant_SideScrolling/Interfaces",
			"Ejemplos/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
