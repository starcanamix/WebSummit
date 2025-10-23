# Strapi investigation
# What is Strapi?

**Strapi** is the leading open-source **Headless CMS**. Strapi gives developers the freedom to use their favorite tools and frameworks while allowing editors to easily manage their content and distribute it anywhere.

**Headless CMS** is a **content management system** that separates the presentation layer (where content is presented) from the backend (where content is managed). **Separating** the **frontend** from the **backend** unlocks your content, making it easier for marketers to manage content independently, and for developers to build faster, automate changes, and manage digital at scale.

  

# Installation process and setup steps for Strapi

**Strapi** can be installed either locally on a computer or on a remote server. **Strapi CLI** (Command Line Interface) installation scripts are the fastest way to get Strapi running locally. The following guide is the installation option most recommended by Strapi.

Before installing **Strapi**, the following requirements must be installed on your computer:

 - **Node.js**: Only Active LTS or Maintenance LTS versions are supported
   (currently v20 and v22). Odd-number releases of Node, known as
   "current" versions of Node.js, are not supported (e.g. v21, v23).
   
  - **Your preferred Node.js package manager**:
	 - **npm** (v6 and above)
	- **yarn**
	- **pnpm**

- **A supported database** is also required for any Strapi project:
	- MySQL
	- MariaDB
	- PostgreSQL
	- SQLite

In a **terminal**, run one of the following commands:

 - `npx create-strapi@latest`
   
 -  `yarn create strapi`
   
 - `pnpm create strapi`

The terminal will ask you a **few questions**. For each of them, if you press Enter instead of typing something, the default answer (Yes) will be used.

If you answered n for "no" to the default (SQLite) database question, the CLI will ask for more questions about the **database**:

 - Give the database a name, define the database host address and port,
   define the database admin username and password, and define whether
   the database will use an SSL connection.

Once all questions have been **answered**, the script will start creating the **Strapi project**.

To start the **Strapi** application, run one of the following commands in the project folder:

- `npm run develop`

- `yarn develop`

The application will **run** on http://localhost:1337/.

Create your first **administrator** by going to the administration panel at:

[http://localhost:1337/admin](http://localhost:1337/admin)

An **administrator** in Strapi is a privileged user who has full **access** to the administration panel. This role is responsible for managing the entire **CMS**, including creating and editing content types, configuring plugins, managing user roles and permissions, and overseeing system settings. The first administrator you create acts as the **super admin**, granting you **complete control** over the environment and enabling you to set up your project according to your needs.

For self-hosted Strapi projects, all your **content** is saved in a database file (by default, SQLite) found in the **.tmp** subfolder in your project's folder.

# Overview of how Strapi works as a headless CMS

**Strapi** functions as a headless CMS by **separating** the content management **backend** from the content presentation **frontend**. This architectural design provides developers with significant flexibility and control.

Here's how **Strapi** works as a **headless CMS**:

-  **Content Modeling and Management**:

	- Strapi provides a user-friendly **admin panel** where content creators can define and manage their content structures using the **Content-Type Builder**. This allows for the creation of various content types (e.g., articles, products, users) and their respective fields (e.g., text, images, dates).

	- Content editors can then populate these content types with **data**, utilizing features like rich text editors, media libraries, and draft/publish workflows.

- **API-Driven Content Delivery**:

	- Unlike traditional CMS platforms, Strapi does not dictate how content is **displayed**. Instead, it exposes content through robust APIs, primarily **RESTful APIs** and **GraphQL APIs**.
	- When content is created or updated in the Strapi admin panel, it is stored in a **database** and made accessible via these **APIs**.

- **Extensibility and Customization**:

	- Strapi is **open-source** and highly extensible. Developers can create custom plugins, add custom fields, and tailor the admin interface to meet specific project requirements.

	- This allows for the creation of highly specialized content management solutions without being constrained by a rigid framework.

In essence, **Strapi** acts as a centralized content repository and API provider, empowering **developers** to build diverse and dynamic user experiences across multiple platforms and devices, while offering **content managers** a dedicated environment for efficient content creation and organization.

  

# Supported databases

According to the **Strapi 5 documentation**, Strapi supports the following databases:

- PostgreSQL
- MySQL / MariaDB
- SQLite

**MSSQL** is **not** listed among the supported databases and attempts to connect to unsupported databases may result in **data loss** or **instability**.

**Workaround (Unofficial)**

Some developers have experimented with workarounds to use MSSQL with Strapi:

- **Use SQLite as the main Strapi database**.

- **Mirror your MSSQL schema** in SQLite.

- **Link SQLite with MSSQL** using external tools or scripts.

- **Manage data via Strapi Admin UI**, while syncing changes to MSSQL.

This setup is **not officially supported** and may require custom development and maintenance.

There were discussions in the Strapi community about allowing **custom connectors** via refactoring the strapi-database package. However, these plans have been **abandoned** as of 2023.

**Our options:**

 1. Using a **middleware or API layer** between Strapi and MSSQL.   
 2. Switching to a supported database like PostgreSQL or MySQL for full
    compatibility.
 3. Building a custom backend using **Node.js** and **Knex.js** directly, which
    does support MSSQL.

**One way of implementing could be: Webhook-Based Sync**

Using **Strapi webhooks** to push data to a custom endpoint whenever content is created/updated.

**Steps:**

1. Set up a **webhook in Strapi** (Settings > Webhooks).

2. Create an **API endpoint** in Node.js that receives webhook payloads.

3. Insert/update the data into MSSQL using an ORM.

For the **opposite way**, our backend could target **API endpoint of Strapi** when it **successfully** processes a request from the frontend and **inserts/updates/deletes** data into our database, by then sending a follow-up HTTP request to Strapi’s API to mirror that data into Strapi’s database.

**This could work but we are losing whole point of Strapi.**

  

# How to use Strapi

### 1. Create and Manage Content Types (Objects)

**Steps:**

1. Go to **Content-Type Builder** in the Strapi Admin Panel.

2. Click **Create new collection type** (for objects like Article, Product, etc.).

3. **Add fields**:

	- Text, Rich Text, Number, Boolean, Date, Media, Relation, etc.

4. Click **Save**.

You can also create **Single Types** for things like Homepage, Settings, etc.

  

### 2. Add and Update Records

**Steps:**

1. Go to **Content Manager**.

2. Select your content (collection) type (e.g., Article).

3. Click **+Create new entry**.

4. Fill in the fields and click **Save** or **Publish**.

You can also **edit existing entries** from the list view.

### 3. Define Nested Objects or Arrays of Objects

**Options:**

- Use **Components**:

	- Go to **Content-Type Builder > Components**.

	- Create a component (e.g., Author Info, Gallery Item).

	- Add **fields** to the component.

	- Use it in your content type as a **repeatable** or **non-repeatable** field.

- You can add field **Relation** when creating object so you can have **one** or **more** objects inside your object depending on relation you selected.

This allows nesting and arrays of structured data.

### 4. Apply Filters and Query Data Effectively

There are multiple ways of applying filters and sort:

- **Through REST API:**

	- **Field filters**: filters[field][$eq]=value

	- **Logical operators**: $and, $or, $not

	- **Relations**: filters[relation][field][$eq]=value

	- **Date filters**: filters[createdAt][$gt]=2025-01-01

	- **Pagination**: pagination[page]=1&pagination[pageSize]=10

	- **Sorting**: sort=field:asc or sort=field:desc

	Examples:

	- `http://localhost:1337/api/users?filters[username][$contains]=john`

	- `http://localhost:1337/api/users?filters[createdAt][$gt]=2025-09-01 (gt - greater than)`

	- `http://localhost:1337/api/users?filters[role][id][$eq] =3 (eq – equals)`

	- `http://localhost:1337/api/users?pagination[page]=2&pagination[pageSize]=10`

	- `http://localhost:1337/api/users?sort=createdAt:desc`

- **Admin Panel Filters:**

	In the **Content Manager**, you can:

	- Filter by field values

	- Sort by columns

	- Search entries

### 5. Restrict Access with Users, Roles, and Permissions

**Steps:**

1. Go to **Settings > Roles & Permissions > Roles**.

2. **Edit** or **Add** new Roles.

3. **Enable** or **disable** access to specific content types and actions (find, create, update, delete).

4. Use **API Tokens** for secure access.

  

You can also:

- Create custom roles with **Content-Type Builder**.

- Assign roles to users manually or via API
- Configure custom expiration time for **JWT tokens** via **environment variables** and the **Strapi plugins file**. This allows you to control how long a token remains **valid**. For example, you can set the expiration by creating the `TOKEN_EXPIRATION_TIME` variable in your `.env` file and define it in `config/plugins.js`. According to **mentor recommendation**, the token should expire after **1 hour** for optimal **security** and session management.

How **.env** file could look like:
```
HOST=0.0.0.0
PORT=1337

APP_KEYS=D4/D0nohL1bvndwpf0BV4Q==,nJS6pGF2Z5dEpngGVFU39w==,/4UudYLLoN7m/+jKJPW37g==,KXru6MW61daJFBTxR6VmmQ==
API_TOKEN_SALT=kOZ0lrdiiAmFJF0tHvBvcw==
ADMIN_JWT_SECRET=WU7hcqd7JVR5XtP4vY4H1A==
TOKEN_EXPIRATION_TIME=1h
TRANSFER_TOKEN_SALT=gfXGwMpkE3mDKEuiaw8I0g==
ENCRYPTION_KEY=Pc4LGLOqHQadPahvq+phvw==

DATABASE_CLIENT=sqlite
DATABASE_HOST=
DATABASE_PORT=
DATABASE_NAME=
DATABASE_USERNAME=
DATABASE_PASSWORD=
DATABASE_SSL=false
DATABASE_FILENAME=.tmp/data.db
JWT_SECRET=k34tXhqZ4cB9t8shmKLWcw==
```
How **config/plugins.ts** file could look like:
```
export default ({ env }) => ({
	'users-permissions': {
		config: {
			jwt: {
				expiresIn:  env("TOKEN_EXPIRATION_TIME"),
			},
		},
	},
});
```

# Additional Features

### 1. Internationalization (i18n)

With the i18n plugin, Strapi supports multi-language content management. You can localize content types and query specific locales via the API, making it suitable for global applications.

### 2. Media Library

Strapi includes a built-in media library for managing images, videos, and documents. Media can be uploaded via the admin panel or API.

### 3. Lifecycle Hooks

Lifecycle hooks allow you to run custom logic before or after CRUD operations. For example, you can validate or transform data before saving it. Hooks are defined per content type and are useful for enforcing business rules.

### 4. Custom Controllers & Services

You can create custom controllers and services to extend Strapi’s backend logic. This is useful for implementing complex operations, custom endpoints, or integrating with external systems.

### 5. Swagger

Swagger (OpenAPI) documentation in Strapi is enabled via the plugin, which you can install using: `npm install @strapi/plugin-documentation`. It automatically generates interactive API docs for all REST endpoints. This feature is especially useful for developers and teams working with external integrations, as it provides clear visibility into available routes, parameters, and models.

### 6. Transfer Token

Transfer Tokens in Strapi are used to securely transfer data between environments or external systems. They allow controlled access to specific API operations without exposing full authentication credentials, making them ideal for CI/CD pipelines or automated deployments.

### 7. Deployment Options

Strapi can be self-hosted on a private server or deployed to cloud platforms such as Heroku, Vercel, AWS, DigitalOcean, or using Docker containers. Deployment typically involves building the admin panel with npm run build, setting environment variables, and running the server with npm run start.

### 8. Admin Dashboard Insights

The Strapi admin panel includes a home dashboard that provides useful statistics such as content counts, recent activity, and plugin status. This gives editors and developers a quick overview of the system’s health and content dynamics.

### 9. API Token Management

Strapi allows you to create and manage API tokens with granular permissions. These tokens are useful for integrating external services or frontend apps securely, and can be scoped to specific actions or content types.

# Strapi Integration Notes
In our integration with Strapi, we discovered:
- To properly fetch related data such as components and images, it's essential to use the `populate` parameter in API requests. For example, when retrieving agenda, we must include `populate[participants]&populate[picture][populate]` to ensure both participant data and image metadata are available. 
- Images in Strapi in API response are stored under field `picture`, and to display them correctly, we need to construct the full URL by appending field `url` to the base Strapi URL.
- When working with Strapi's REST API, it's important to understand that the actual content returned from endpoints is nested inside a `data` object. This means that when you fetch resources like lectures, events, or users, the useful information is not at the root of the response but inside `response.data`. For example, if you request a list of lectures, the structure of the response will look like `{ data: [...] }`, and each item inside that array will contain its attributes under `data.attributes`. Therefore, to access fields like `title`, `event_Time_Start`, or `participants`, you need to navigate through `response.data[i].attributes`. This structure is consistent across almost all content types and is especially important when working with populated fields, as those also appear nested within the `attributes` object.
- While working with Strapi's API, we encountered issues when sending `PUT` requests to update content. One common problem was that Strapi expects the payload to follow a specific structure, where the actual data must be nested inside a `data` object. For example, when updating a lecture or participant list, the request body must be formatted as `{ data: { ...fields } }`. Another challenge was that Strapi requires the full object to be sent, not just the changed fields, especially when dealing with arrays.
- To authenticate users in Strapi, a login request must be sent to the `auth/local` endpoint with a payload containing the user's credentials. The request body should include two required fields: `identifier` and `password`. This is typically represented in code as a `StrapiLoginRequest` object with properties `identifier` and `password`. Upon successful authentication, Strapi responds with a object that contains a `jwt` token. This token is then used for authenticated requests by including it in the `Authorization` header as a `Bearer {token}`. 
- During development, we also discovered that when sending `PUT` and `GET` requests, the standard `id` field is not what Strapi expects. Strapi expects `documentId` instead of just `id`. This distinction is important because failing to use `documentId` can result in the request being ignored or misrouted. Therefore, when constructing update payloads or calling endpoints like `agendas/{id}`, we ensure that the correct identifier field is used.