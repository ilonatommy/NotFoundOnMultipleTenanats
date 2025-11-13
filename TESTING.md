# Test Cases for Multi-Tenant 404 Handling

## ✅ **UI Requests - Should Get HTML NotFound Pages**

### Test Case 1: Tenant1 Unknown Page
- **URL**: `http://localhost:5271/unknown-page`
- **Expected**: 
  - HTTP 404 status
  - HTML page renders with "Page Not Found - Tenant1"
  - Shows Tenant1 details (ID: 1, Path: /)
  - Navigation menu displays

### Test Case 2: Tenant2 Unknown Page  
- **URL**: `http://localhost:5271/site2/unknown-page`
- **Expected**:
  - HTTP 404 status
  - HTML page renders with "Page Not Found - Tenant2"
  - Shows Tenant2 details (ID: 2, Path: /site2)
  - Navigation menu displays

### Test Case 3: Tenant1 Deep Unknown Path
- **URL**: `http://localhost:5271/some/deep/path/that/does/not/exist`
- **Expected**:
  - HTTP 404 status
  - HTML NotFound page for Tenant1
  - Tenant1 context preserved

### Test Case 4: Tenant2 Deep Unknown Path
- **URL**: `http://localhost:5271/site2/another/missing/route`
- **Expected**:
  - HTTP 404 status  
  - HTML NotFound page for Tenant2
  - Tenant2 context preserved

---

## ✅ **API Requests - Should Get JSON 404 Responses**

### Test Case 5: API Endpoint - Missing Product
- **URL**: `http://localhost:5271/api/products/999`
- **Expected**:
  - HTTP 404 status
  - **JSON response**: `{"message":"Product with ID 999 not found"}`
  - **NO HTML** NotFound page

### Test Case 6: API Endpoint - Unknown API Path
- **URL**: `http://localhost:5271/api/nonexistent`
- **Expected**:
  - HTTP 404 status
  - Simple 404 response (not HTML NotFound page)
  - No tenant-specific NotFound rendering

### Test Case 7: Tenant2 API Endpoint
- **URL**: `http://localhost:5271/site2/api/products/999`  
  *(if your API supports tenant paths)*
- **Expected**:
  - HTTP 404 status
  - JSON response (not HTML)

---

## ✅ **Static Files - Should Get Natural 404**

### Test Case 8: Missing JavaScript File
- **URL**: `http://localhost:5271/nonexistent.js`
- **Expected**:
  - HTTP 404 status
  - **Network-level failure** (no HTML content)
  - Browser shows ERR_HTTP_RESPONSE_CODE_FAILURE or similar

### Test Case 9: Missing CSS File
- **URL**: `http://localhost:5271/missing-styles.css`
- **Expected**:
  - HTTP 404 status
  - Network-level failure (no HTML)

### Test Case 10: Missing Image
- **URL**: `http://localhost:5271/images/missing.png`
- **Expected**:
  - HTTP 404 status
  - Network-level failure (no HTML)

---

## ✅ **Framework Paths - Should Work Normally**

### Test Case 11: Blazor Framework Files
- **URL**: `http://localhost:5271/_framework/blazor.webassembly.js`
- **Expected**:
  - HTTP 200 (file should exist and load)
  - JavaScript file content
  - No NotFound page

### Test Case 12: Missing Framework File
- **URL**: `http://localhost:5271/_framework/nonexistent-file.js`
- **Expected**:
  - HTTP 404 status
  - Network-level failure (no HTML NotFound page)

---

## ✅ **Valid Routes - Should Work Normally**

### Test Case 13: Tenant1 Home Page
- **URL**: `http://localhost:5271/`
- **Expected**:
  - HTTP 200 status
  - Home page renders correctly
  - Shows Tenant1 context

### Test Case 14: Tenant2 Home Page
- **URL**: `http://localhost:5271/site2`
- **Expected**:
  - HTTP 200 status
  - Home page renders with Tenant2 context

### Test Case 15: Valid API Endpoint
- **URL**: `http://localhost:5271/api/products/1`
- **Expected**:
  - HTTP 200 status
  - JSON response: `{"id":1,"name":"Product 1","price":10.50}`
