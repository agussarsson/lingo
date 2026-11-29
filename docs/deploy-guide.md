# Deploying Lingo (Free Tier: Render + Neon + Resend)

Lingo ships with a single multi-stage `Dockerfile` that compiles the React frontend and `.NET 9` API into one container (same-origin `HttpOnly` cookies, automatic EF Core migrations on startup, non-root user, security headers, per-IP rate limiting, account lockout, and email threat alerts).

## 1. Create a Free PostgreSQL Database (Neon)
1. Go to https://neon.tech and create a free project named `lingo`.
2. Copy the PostgreSQL connection string and convert it to Npgsql format:
   ```text
   Host=<your-neon-host>;Port=5432;Database=neondb;Username=<user>;Password=<password>;SSL Mode=Require;Trust Server Certificate=true
   ```

## 2. Create a Free Email Alert Key (Resend)
1. Go to https://resend.com (free tier: 3,000 emails/month) and create an API key (`re_...`).
2. Note the email address where you want security alerts delivered (`ALERT_EMAIL_TO`).

## 3. Deploy to Render (Free Tier)
1. Push your repo to GitHub (`agussarsson/lingo`).
2. Go to https://render.com → **New +** → **Web Service** → connect `agussarsson/lingo` (Render will detect `Dockerfile` automatically, or use **Blueprint** to load `render.yaml`).
3. Set these **Environment Variables** in Render:
   | Variable | Value |
   | :--- | :--- |
   | `ConnectionStrings__Default` | Your Neon Npgsql connection string |
   | `INVITE_CODE` | A secret code you choose (required to register accounts; blocks bots) |
   | `RESEND_API_KEY` | Your Resend API key (`re_...`) |
   | `ALERT_EMAIL_TO` | Your email address for security alerts |
4. Click **Deploy**! Render builds the Docker image, `.NET 9` automatically runs all EF Core migrations on Neon, and your app is live over HTTPS.
5. Open your Render URL on your phone, tap **Create an account**, enter your `INVITE_CODE`, and create your personal account!
