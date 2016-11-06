
#solution name to build
$solutionName = "ABUsersGroupsModelExtCall"

#set version
$versionMajor = "1"
$versionMinor = "1"
$versionBuild = GetVersionBuild
$versionRevision = "2"
#build version number
$assemblyVersion = GetVersion $versionMajor $versionMinor $versionBuild $versionRevision
$fileVersion = $assemblyVersion

#base folder for of the solution
$baseDir  = Resolve-Path .\..\

#release folder for of the solution
$releaseDir = Resolve-Path .\..\..\Release

#builder parameters
$buildDebugAndRelease = $false
$treatWarningsAsErrors = $true
$releaseDebugFiles = $false

#remove elder release builds for the actual version
$removeElderReleaseWithSameVersion = $true

#folders and files to exclude from the packaged release Source
$releaseSrcExcludeFolders = @('"_DevTools"', '".git"');
$releaseSrcExcludeFiles = @('".git*"');

#builds array
#include here all the solutions file to build	
$builds = @(
	@{
		#solutions filename (.sln)
		Name = "ABUsersGroupsModelExtCall";
		#msbuild optionals contants
		Constants = "";
		#projects to exclude from the release binary package
		ReleaseBinExcludeProjects = @(
			@{
				Name = "ABUsersGroupsModelExtCall_PM1.Test";
			},
			@{
				Name = "ABUsersGroupsModelExtCall_PM1.TestConsole";
			},
			@{
				Name = "ABUsersGroupsModelExtCall_SM1.Test";
			},
			@{
				Name = "ABUsersGroupsModelExtCall_SM1.TestConsole";
			},
			@{
				Name = "ABUsersGroupsModelExtCall_UPLDAPM1.Test";
			},
			@{
				Name = "ABUsersGroupsModelExtCall_UPLDAPM1.TestConsole";
			},
			@{
				Name = "ABUsersGroupsModelExtCall_UPM1.Test";
			},
			@{
				Name = "ABUsersGroupsModelExtCall_UPM1.TestConsole";
			}
		);
		#files to include in the release binary package
		ReleaseBinIncludeFiles = @();
		#unit tests to run
		Tests = @(
			@{
				Name = "ABUsersGroupsModelExtCall_PM1.Test";
				TestDll = "ABUsersGroupsModelExtCall_PM1.Test.dll"
			},
			@{
				Name = "ABUsersGroupsModelExtCall_SM1.Test";
				TestDll = "ABUsersGroupsModelExtCall_SM1.Test.dll"
			},
			@{
				Name = "ABUsersGroupsModelExtCall_UPLDAPM1.Test";
				TestDll = "ABUsersGroupsModelExtCall_UPLDAPM1.Test.dll"
			},
			@{
				Name = "ABUsersGroupsModelExtCall_UPM1.Test";
				TestDll = "ABUsersGroupsModelExtCall_UPM1.Test.dll"
			}
		);
		#commands to run before packaging of the release source
		ReleaseSrcCmd = @();
		#commands to run before packaging of the release source
		ReleaseBinCmd = @(
			@{
				Cmd = ".\copylicense.bat"
			}
		);
	};
)