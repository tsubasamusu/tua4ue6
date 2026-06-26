// Copyright (c) 2026, tsubasamusu All rights reserved.

using UnrealBuildTool;

public class TsubasamusuCommon : ModuleRules
{
	public TsubasamusuCommon(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = ModuleRules.PCHUsageMode.UseExplicitOrSharedPCHs;
		bUseUnity = false;
		
		PublicDependencyModuleNames.AddRange(new string[]
		{
			"Core"
		});

		PrivateDependencyModuleNames.AddRange(new string[]
		{
			"UnrealEd",
			"CoreUObject",
			"Engine"
		});
	}
}
