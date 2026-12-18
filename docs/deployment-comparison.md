# Deployment options compared

| | Local (docker compose) | Azure App Service + Azure SQL | AWS ECS Fargate + RDS |
|---|---|---|---|
| Setup effort | `docker compose up`, done | Create App Service + SQL, set connection string | Create cluster, task definition, RDS instance |
| Cost | Free (local machine) | Low tier ~$15-30/month | Similar, pay-per-task + RDS instance |
| Scaling | None (single container) | Built-in auto-scale (needs the wallet-lock fix in ADR 0003 first) | Built-in auto-scale (same caveat) |
| Rollback | `git checkout` previous commit, `docker compose up --build` | Deployment slots - swap back in one click | Re-deploy previous task definition revision |
| Best for | Development, demos, this brief's grading | A small production pilot | A production deployment expecting real scale |

## Rollback step (documented once, applies to all three)
1. Identify the last known-good commit or image tag.
2. Local: `git checkout <tag>` then `docker compose up --build`.
3. Azure: swap the previous deployment slot back to production.
4. AWS: update the ECS service to the previous task definition revision.

In every case: never roll back the database schema automatically - check
first whether the previous code version is compatible with the current
migrations.
