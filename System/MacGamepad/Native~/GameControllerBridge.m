// macOS の GameController から読んだパッドの入力を、Unity の GamepadState の形で渡す
#import <Foundation/Foundation.h>
#import <GameController/GameController.h>
#import <IOKit/hid/IOHIDLib.h>
#import <IOKit/hidsystem/IOHIDLib.h>

#define EXPORT __attribute__((visibility("default")))

// UnityEngine.InputSystem.LowLevel.GamepadState と同じ並び
typedef struct {
    uint32_t buttons;
    float leftStickX, leftStickY, rightStickX, rightStickY, leftTrigger, rightTrigger;
} BridgedGamepadState;

// UnityEngine.InputSystem.LowLevel.GamepadButton と同じ番号
enum { DpadUp, DpadDown, DpadLeft, DpadRight, North, East, South, West, LeftStick, RightStick, LeftShoulder, RightShoulder, Start, Select };

static uint32_t Bit(GCControllerButtonInput *button, int index) { return button.isPressed ? 1u << index : 0u; }

static NSArray<GCController *> *Pads(void) {
    return [GCController.controllers filteredArrayUsingPredicate:[NSPredicate predicateWithBlock:^BOOL(GCController *pad, NSDictionary *_) { return pad.extendedGamepad != nil; }]];
}

static NSSet *HidDevices(NSDictionary *match) {
    IOHIDManagerRef manager = IOHIDManagerCreate(kCFAllocatorDefault, kIOHIDOptionsTypeNone);
    IOHIDManagerSetDeviceMatching(manager, (__bridge CFDictionaryRef)match);
    NSSet *devices = CFBridgingRelease(IOHIDManagerCopyDevices(manager));
    CFRelease(manager);
    return devices;
}

static BOOL ActsAsKeyboard(IOHIDDeviceRef device) {
    NSArray *pairs = (__bridge NSArray *)IOHIDDeviceGetProperty(device, CFSTR(kIOHIDDeviceUsagePairsKey));
    for (NSDictionary *pair in pairs) {
        if ([pair[@kIOHIDDeviceUsagePageKey] intValue] == kHIDPage_GenericDesktop && [pair[@kIOHIDDeviceUsageKey] intValue] == kHIDUsage_GD_Keyboard) return YES;
    }
    return NO;
}

// キーボードを兼ねるパッドがつながっていて、それを HID から読むための「入力監視」の許可が無ければ 1
EXPORT int GameControllerBridge_IsHidBlocked(void) {
    @autoreleasepool {
        if (IOHIDCheckAccess(kIOHIDRequestTypeListenEvent) == kIOHIDAccessTypeGranted) return 0;
        for (id device in HidDevices(@{@kIOHIDDeviceUsagePageKey: @(kHIDPage_GenericDesktop), @kIOHIDDeviceUsageKey: @(kHIDUsage_GD_GamePad)})) {
            if (ActsAsKeyboard((__bridge IOHIDDeviceRef)device)) return 1;
        }
        return 0;
    }
}

// その機種を GameController からも読めるなら 1
EXPORT int GameControllerBridge_Supports(int vendorId, int productId) {
    @autoreleasepool {
        for (id device in HidDevices(@{@kIOHIDVendorIDKey: @(vendorId), @kIOHIDProductIDKey: @(productId)})) {
            if ([GCController supportsHIDDevice:(__bridge IOHIDDeviceRef)device]) return 1;
        }
        return 0;
    }
}

EXPORT int GameControllerBridge_Count(void) {
    @autoreleasepool { return (int)Pads().count; }
}

EXPORT int GameControllerBridge_Read(int index, BridgedGamepadState *state) {
    @autoreleasepool {
        NSArray<GCController *> *pads = Pads();
        if (index < 0 || index >= (int)pads.count) return 0;
        GCExtendedGamepad *pad = pads[index].extendedGamepad;
        state->buttons = Bit(pad.dpad.up, DpadUp) | Bit(pad.dpad.down, DpadDown) | Bit(pad.dpad.left, DpadLeft) | Bit(pad.dpad.right, DpadRight)
            | Bit(pad.buttonY, North) | Bit(pad.buttonB, East) | Bit(pad.buttonA, South) | Bit(pad.buttonX, West)
            | Bit(pad.leftThumbstickButton, LeftStick) | Bit(pad.rightThumbstickButton, RightStick)
            | Bit(pad.leftShoulder, LeftShoulder) | Bit(pad.rightShoulder, RightShoulder)
            | Bit(pad.buttonMenu, Start) | Bit(pad.buttonOptions, Select);
        state->leftStickX = pad.leftThumbstick.xAxis.value;
        state->leftStickY = pad.leftThumbstick.yAxis.value;
        state->rightStickX = pad.rightThumbstick.xAxis.value;
        state->rightStickY = pad.rightThumbstick.yAxis.value;
        state->leftTrigger = pad.leftTrigger.value;
        state->rightTrigger = pad.rightTrigger.value;
        return 1;
    }
}
