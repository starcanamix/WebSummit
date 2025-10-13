export default ({ env }) => ({
    'users-permissions': {
        config: {
            jwt: {
                expiresIn: env("TOKEN_EXPIRATION_TIME"),
            },
        },
    },
});
