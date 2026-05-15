PROJECT="Glitch Adventure"
PROJECT_PLUGIN_FOLDER="Assets/Plugins"
# UNITY_PATH="C:/Program Files/Unity/Hub/Editor/2022.3.37f1/Editor/Unity.exe"
BUILD_DIR=Builds
BUILD_TARGET?=StandaloneWindows64

HELPER_DLL_PATH=Helper/Helper/bin/Release/net472/Helper.dll
OBFUSCATED_DIR=Obfuscated
CONFUSER_TOOL_PATH=Tools/ConfuserEx
CONFUSER_TOOL_BINARY=Confuser.CLI.exe
CONFUSER_PROJECT=protect.crproj

ifeq ($(OS),Windows_NT)
	CONFUSER_CMD = $(CONFUSER_TOOL_PATH)/$(CONFUSER_TOOL_BINARY) $(CONFUSER_TOOL_PATH)/$(CONFUSER_PROJECT)
	UNITY_PATH?="C:/Program Files/Unity/Hub/Editor/2022.3.37f1/Editor/Unity.exe"
else 
	CONFUSER_CMD = mono $(CONFUSER_TOOL_PATH)/$(CONFUSER_TOOL_BINARY) $(CONFUSER_TOOL_PATH)/$(CONFUSER_PROJECT)
	UNITY_PATH?=$(shell echo $$HOME)/Unity/Hub/Editor/2022.3.37f1/Editor/Unity
endif

.PHONY: all build-helper obfuscate-helper build-game clean-game

all: build-game

build-helper:
	@echo "Building Helper library..."
	dotnet build Helper/Helper/Helper.csproj -c Release

obfuscate-helper: build-helper
	@echo "Obfuscating Helper.dll..."
	$(CONFUSER_CMD)

	@echo "Copying obfuscated Helper.dll to Unity Plugins..."
	cp $(CONFUSER_TOOL_PATH)/$(OBFUSCATED_DIR)/Helper.dll $(PROJECT)/$(PROJECT_PLUGIN_FOLDER)/Helper.dll


build-game: obfuscate-helper
	@echo "Building Unity Game..."
	$(UNITY_PATH) -quit -batchmode -nographics \
		-buildTarget $(BUILD_TARGET) \
		-projectPath $(PROJECT) \
		-executeMethod BuildScript.PerformBuild $(BUILD_TARGET) \
		-logFile build.log

clean-game:
	rm -rf $(BUILD_DIR)


