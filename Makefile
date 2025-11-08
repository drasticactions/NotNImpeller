SCRIPT_DIR = $(PWD)
SDK_DIR = $(SCRIPT_DIR)/impeller_sdk/$(PLATFORM)
RUNTIME_FOLDER = $(SCRIPT_DIR)/runtime
FLUTTER_SHA := 00e8d9fb5b9d8ea15f409121b1c36589a8da4ed4
PLATFORM := linux-x64

sdk: $(SDK_DIR)

binding:
	if [ ! -d "$(SDK_DIR)" ]; then \
		$(MAKE) download-linux-x64; \
	fi
	@echo "Generating bindings..."
	cd $(SCRIPT_DIR)/bindings/impeller-bindings && cargo build --release
	cd $(SCRIPT_DIR)/bindings/impeller-bindings && cargo run

download-linux-x64:
	$(SCRIPT_DIR)/download_impeller.sh download $(FLUTTER_SHA) \
		--platform linux-x64 \
		--extract \
		--output ./impeller_sdk
	mkdir -p $(RUNTIME_FOLDER)/linux-x64
	cp -r ./impeller_sdk/linux-x64/lib/* $(RUNTIME_FOLDER)/linux-x64

download-darwin-x64:
	$(SCRIPT_DIR)/download_impeller.sh download $(FLUTTER_SHA) \
		--platform darwin-x64 \
		--extract \
		--output ./impeller_sdk
	mkdir -p $(RUNTIME_FOLDER)/macos-x64
	cp -r ./impeller_sdk/darwin-x64/lib/* $(RUNTIME_FOLDER)/macos-x64

download-darwin-arm64:
	$(SCRIPT_DIR)/download_impeller.sh download $(FLUTTER_SHA) \
		--platform darwin-arm64 \
		--extract \
		--output ./impeller_sdk
	mkdir -p $(RUNTIME_FOLDER)/macos-arm64
	cp -r ./impeller_sdk/darwin-arm64/lib/* $(RUNTIME_FOLDER)/macos-arm64

lipo-darwin:
	@echo "Creating universal binary for Darwin..."
	mkdir -p $(RUNTIME_FOLDER)/macos
	lipo -create \
		$(SCRIPT_DIR)/impeller_sdk/darwin-x64/lib/libimpeller.dylib \
		$(SCRIPT_DIR)/impeller_sdk/darwin-arm64/lib/libimpeller.dylib \
		-output $(RUNTIME_FOLDER)/macos/libimpeller.dylib
	@echo "Universal binary created at $(RUNTIME_FOLDER)/macos/libimpeller.dylib"

native-sdk: download-linux-x64 download-darwin-x64 download-darwin-arm64 lipo-darwin

clean:
	rm -rf build
	rm -rf output
	rm -rf impeller_sdk
	find runtime -type d -mindepth 1 -exec rm -r {} +