
# Premium Calculator (React + Vite)

This project is a small React + Vite frontend that provides a modern UI for calculating a monthly insurance premium. It was updated to use Material UI (MUI) components and includes an occupation dropdown populated from the backend. The occupation selection now triggers an automatic premium calculation when the full form is valid.

Below are setup steps, configuration details, API contract, and troubleshooting notes.

## Prerequisites

- Node.js (v16+ recommended)
- npm (or yarn/pnpm)

## Install

From the project root:

```bash
npm install
```

This project uses MUI and date-picker packages. The important dependencies (already in package.json) include:

- @mui/material, @mui/icons-material, @emotion/react, @emotion/styled
- @mui/x-date-pickers, @date-io/dayjs, dayjs

If you add/remove dependencies, re-run `npm install`.

## Available scripts

- `npm run dev` — start Vite dev server (HMR)
- `npm run build` — build production bundle
- `npm run preview` — preview the production build locally
- `npm run lint` — run ESLint (if configured)

## Dev server proxy (CORS)

To avoid CORS issues during development the Vite server is configured with a proxy that forwards `/api` requests to the backend. The configuration lives in `vite.config.js` and looks like:

```js
// vite.config.js (excerpt)
server: {
	proxy: {
		'/api': {
			target: 'http://localhost:5018',
			changeOrigin: true,
			secure: false,
		}
	}
}
```

If your backend runs on a different host/port, update `vite.config.js` and restart the dev server.

## API contract (expected endpoints)

The frontend expects the backend to expose two endpoints (development proxy rewrites `/api` to your backend):

1. GET /api/v1/Premium/occupations

Response: JSON array of occupation objects. The component renders the `name` value and sends it back as the selected occupation value. Example:

```json
[ 
	{ "id": 1, "name": "Teacher" },
	{ "id": 2, "name": "Engineer" }
]
```

2. POST /api/v1/Premium/calculate

Request body: JSON object with the form fields (all required):

```json
{
	"name": "John Doe",
	"ageNextBirthday": 36,
	"dateOfBirth": "1989-05",    
	"occupation": "Engineer",    // occupation name (string)
	"deathSumInsured": 100000
}
```

Response: JSON containing the calculated premium. The frontend accepts either `monthlyPremium` or `premium` in the response. Example:

```json
{ "monthlyPremium": 123.45 }
```

Notes:
- The occupation dropdown currently uses the occupation `name` as the selected value (not the id). If you prefer to send the `id`, update `src/components/PremiumCalculator.jsx` where `MenuItem` value is set.
- For production, configure proper CORS on the backend to allow requests from your deployed frontend origin.

## Files changed / important files

- `src/components/PremiumCalculator.jsx` — main form UI (MUI), occupation fetch, validation, performs API calls. Automatic calculation is triggered when the occupation value changes and the full form validates.
- `src/App.jsx` — app wrapper and MUI theme; adds a professional background and centers the form.
- `vite.config.js` — dev proxy configuration for `/api` → backend
- `package.json` — dependencies include MUI and date-picker packages

If you remove the CSS-based styles, the project now uses MUI styling and theming.

## How it works (behavior)

- All inputs are mandatory. The form validates on submit and when triggering auto-calculation.
- When the user changes the `occupation` dropdown, the component:
	1. updates the local form state,
	2. validates the entire form,
	3. if validation passes, automatically posts the form to `/api/v1/Premium/calculate` and displays the returned monthly premium.
- Manual submit via the Calculate button still works and uses the same request path.

## Troubleshooting

- CORS errors in development: ensure your dev server is running (`npm run dev`) and the proxy `vite.config.js` target is correct. The dev proxy avoids browser CORS by forwarding requests.
- API errors: check browser console and network tab to see request/response. The app shows a snackbar on success/error.
- Occupations not loading: ensure the GET occupations endpoint returns JSON (200) and an array. If the backend uses a different path, update `src/components/PremiumCalculator.jsx`.

## Quick start

1. Install deps

```bash
npm install
```

2. Start dev server

```bash
npm run dev
```

3. Open the app at the URL shown by Vite (usually http://localhost:5173)

Fill all fields and either change the occupation to trigger auto-calculation or click the Calculate button.


## Assumptions and clarifications

The following assumptions were made while implementing the frontend and describing the API contract above. They clarify expected inputs/outputs, behavior, and limitations so backend and frontend teams can align.

- Inputs & formats
	- `name`: non-empty string.
	- `dateOfBirth`: stored and sent as a month-precision string in `YYYY-MM` format (uses the MUI month picker). The backend should accept and interpret this format.
	- `ageNextBirthday`: integer. The frontend does not recalc this automatically from `dateOfBirth`; the value should be consistent with the DOB if the backend expects it.
	- `deathSumInsured`: numeric monetary value. The frontend sends a plain number (assumed to be in the currency/unit your backend expects). Currency/localization is not handled by the UI.

- Occupation handling
	- The frontend currently uses the occupation `name` (string) as the selected value and posts that value in the request body. If you prefer a stable identifier, switch the component to use `id` and send `occupationId` instead.

- API request/response expectations
	- GET `/api/v1/Premium/occupations` returns an array of objects with at least `{ id, name }`.
	- POST `/api/v1/Premium/calculate` expects the JSON body shape shown above. The response should include either `monthlyPremium` (preferred) or `premium`. The frontend will read `monthlyPremium` first, then fall back to `premium`.

- Validation & edge cases
	- The UI validates that fields are present but does not enforce strict domain rules (for example, minimum/maximum ages or sum insured ranges). The backend should perform authoritative validation and return clear error messages.
	- Age limits (min/max) are not enforced by default in the frontend. Add explicit checks if your product requires them.

- Date & rounding behavior
	- Monthly premium values are displayed rounded to two decimal places in the UI. If your backend returns values in a different unit (for example, annual premium or integers in cents), document that and update the frontend conversion logic.

- Behavior & performance
	- Auto-calculation is triggered when the occupation changes and the entire form validates. There is no debounce by default. If the UI will trigger calculations frequently (more fields triggering auto-calc), add a debounce (e.g., 200–500ms) and cancel inflight requests.
	- No client-side caching of calculated premiums is implemented.

- Security & deployment
	- Development uses Vite proxy to avoid CORS. Production deployments must configure CORS or route API calls through the same origin.
	- The sample app does not include authentication. If the API requires auth, add token handling and secure storage on the client.

- Localization & currency
	- The UI assumes a default locale (en-US style formatting). Currency symbols and locale-specific formatting are not automatically applied; add i18n/number-formatting if required.

- Error handling
	- The app surfaces server errors via a snackbar and logs details to the console. For production, consider richer error handling and user-friendly messages.
