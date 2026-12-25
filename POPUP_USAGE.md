# Global Popup Utility - Usage Guide

## Overview
The global popup utility (`js/popup.js`) replaces all `alert()` calls with beautiful animated popup messages that match your MindBalance theme.

## Features
- ✅ Replaces native `alert()` function automatically
- ✅ Supports multiple message types (success, error, info, warning)
- ✅ Theme-aware colors for each type
- ✅ Smooth animated entrance/exit
- ✅ Works across all pages

## Setup

### 1. Include the Script
Add this script tag **before** your other scripts in any HTML file:

```html
<script src="js/popup.js"></script>
```

**Example:**
```html
<head>
    <!-- Your other scripts -->
    <script src="js/popup.js"></script>
    <script src="js/authModal.js"></script>
    <script src="your-script.js"></script>
</head>
```

### 2. Include CSS (if not already included)
The popup styles are in `breathing.css`. If you want to use popups on other pages, you can:
- Copy the popup CSS to a global stylesheet, OR
- Include `breathing.css` on those pages

## Usage

### Method 1: Native Alert Replacement (Automatic)
The utility automatically replaces `alert()`:

```javascript
// This will show as an animated popup!
alert('This is a notice message');
```

### Method 2: Type-Specific Functions

#### Success Message (Golden/Green theme)
```javascript
showSuccess('Well Done!', 'Your action was successful!');
showSuccess('Success', 'Techniques loaded successfully');
```

#### Error Message (Red theme)
```javascript
showError('Error', 'Something went wrong!');
showError('Failed', 'Unable to save your data');
```

#### Info Message (Blue theme)
```javascript
showInfo('Information', 'Please complete all fields');
showInfo('Notice', 'Session duration required');
```

#### Warning Message (Yellow theme)
```javascript
showWarning('Warning', 'Are you sure you want to continue?');
showWarning('Caution', 'This action cannot be undone');
```

#### Generic Alert (Info style)
```javascript
showAlert('This is a generic message');
// Or use native alert() - it's replaced automatically
alert('This also works!');
```

### Method 3: Custom Popup
```javascript
showPopup('Custom Title', 'Custom message here', 'success');
// Types: 'success', 'error', 'info', 'warning'
```

## Examples

### In breathing.js
```javascript
// Before
alert('Session complete! Great job!');

// After - Success message
showSuccess('Session Complete!', 'Great job! Your breathing session is complete.');
```

### Error Handling
```javascript
// Before
alert('Failed to load data');

// After - Error message
showError('Load Failed', 'Unable to load breathing techniques. Please try again.');
```

### Form Validation
```javascript
// Before
alert('Please fill in all required fields');

// After - Info message
showInfo('Form Validation', 'Please fill in all required fields');
```

### Warnings
```javascript
// Before
alert('Duration must be between 1 and 60 minutes');

// After - Warning message
showWarning('Invalid Duration', 'Duration must be between 1 and 60 minutes');
```

## Available Functions

| Function | Description | Theme Color |
|----------|-------------|-------------|
| `alert(message)` | Replaced automatically, shows as info popup | Blue |
| `showAlert(message)` | Generic alert popup | Blue |
| `showSuccess(title, message)` | Success message | Golden/Green |
| `showError(title, message)` | Error message | Red |
| `showInfo(title, message)` | Information message | Blue |
| `showWarning(title, message)` | Warning message | Yellow |
| `showPopup(title, message, type)` | Custom popup with type | Based on type |
| `closeGlobalPopup()` | Manually close popup | - |

## Global Availability

All functions are available globally (on `window` object), so you can use them anywhere:
- In inline event handlers: `onclick="showSuccess('Title', 'Message')"`
- In script tags
- In external JavaScript files
- In dynamically loaded content

## Styling

The popup automatically uses theme colors:
- **Success**: Golden beige to golden brown gradient
- **Error**: Red gradient
- **Info**: Blue gradient
- **Warning**: Yellow gradient

Colors are defined in CSS variables and can be customized in `breathing.css`.

## Close Behavior

Users can close the popup by:
1. Clicking the "Continue" button
2. Clicking outside the popup (on the backdrop)
3. Programmatically: `closeGlobalPopup()`

## Notes

- The popup HTML is automatically injected when first used
- Multiple popup instances cannot be shown simultaneously
- The popup has a high z-index (10000) to appear above all content
- All animations are smooth and performant

## Migration Guide

To replace existing `alert()` calls:

1. **Find all alerts:**
   ```bash
   # Search for alert( in your codebase
   grep -r "alert(" .
   ```

2. **Replace based on context:**
   - Success messages → `showSuccess()`
   - Errors → `showError()`
   - Warnings → `showWarning()`
   - Info → `showInfo()` or keep `alert()`

3. **Include the script:**
   - Add `<script src="js/popup.js"></script>` to your HTML files

4. **Test:**
   - Verify all popups display correctly
   - Check that animations work smoothly
   - Ensure colors match your theme

That's it! All your alerts are now beautiful animated popups! 🎉

