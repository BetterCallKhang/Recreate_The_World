using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RecreateTheWorld.Api.Core.Domain.Entities;

namespace RecreateTheWorld.Api.Core.Persistence;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }

    public virtual DbSet<Armor> Armors { get; set; }

    public virtual DbSet<Character> Characters { get; set; }

    public virtual DbSet<Consumable> Consumables { get; set; }

    public virtual DbSet<CraftingRecipe> CraftingRecipes { get; set; }

    public virtual DbSet<Enemy> Enemies { get; set; }

    public virtual DbSet<EnemyDrop> EnemyDrops { get; set; }

    public virtual DbSet<EnemyDropItem> EnemyDropItems { get; set; }

    public virtual DbSet<FlywaySchemaHistory> FlywaySchemaHistories { get; set; }

    public virtual DbSet<GameVersion> GameVersions { get; set; }

    public virtual DbSet<Guide> Guides { get; set; }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<Map> Maps { get; set; }

    public virtual DbSet<News> News { get; set; }

    public virtual DbSet<Npc> Npcs { get; set; }

    public virtual DbSet<PlayerArmor> PlayerArmors { get; set; }

    public virtual DbSet<PlayerCharacter> PlayerCharacters { get; set; }

    public virtual DbSet<PlayerConsumable> PlayerConsumables { get; set; }

    public virtual DbSet<PlayerItem> PlayerItems { get; set; }

    public virtual DbSet<PlayerQuest> PlayerQuests { get; set; }

    public virtual DbSet<PlayerQuestObjective> PlayerQuestObjectives { get; set; }

    public virtual DbSet<PlayerSafe> PlayerSaves { get; set; }

    public virtual DbSet<PlayerSkill> PlayerSkills { get; set; }

    public virtual DbSet<PlayerWeapon> PlayerWeapons { get; set; }

    public virtual DbSet<Portal> Portals { get; set; }

    public virtual DbSet<Quest> Quests { get; set; }

    public virtual DbSet<QuestObjective> QuestObjectives { get; set; }

    public virtual DbSet<QuestReward> QuestRewards { get; set; }

    public virtual DbSet<RecipeItem> RecipeItems { get; set; }

    public virtual DbSet<SaveSlot> SaveSlots { get; set; }

    public virtual DbSet<SaveSlot1> SaveSlots1 { get; set; }

    public virtual DbSet<Scene> Scenes { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Weapon> Weapons { get; set; }

    public virtual DbSet<WorldChapterProgress> WorldChapterProgresses { get; set; }

    public virtual DbSet<WorldPortalUnlock> WorldPortalUnlocks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("activity_logs_pkey");

            entity.ToTable("activity_logs");

            entity.HasIndex(e => e.CreatedAt, "idx_activity_logs_created_at");

            entity.HasIndex(e => e.UserId, "idx_activity_logs_user_id");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(100)
                .HasColumnName("action");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType)
                .HasMaxLength(100)
                .HasColumnName("entity_type");
            entity.Property(e => e.Metadata)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.ActivityLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_activity_logs_user_id");
        });

        modelBuilder.Entity<Armor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("armors_pkey");

            entity.ToTable("armors");

            entity.HasIndex(e => e.ItemId, "uq_armors_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ClassName)
                .HasMaxLength(20)
                .HasColumnName("class_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CriticalDamageBonus)
                .HasPrecision(6, 2)
                .HasColumnName("critical_damage_bonus");
            entity.Property(e => e.CriticalRateBonus)
                .HasPrecision(5, 2)
                .HasColumnName("critical_rate_bonus");
            entity.Property(e => e.DefenseBonus)
                .HasDefaultValue(0)
                .HasColumnName("defense_bonus");
            entity.Property(e => e.HpBonus)
                .HasDefaultValue(0)
                .HasColumnName("hp_bonus");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ManaBonus)
                .HasDefaultValue(0)
                .HasColumnName("mana_bonus");
            entity.Property(e => e.Rarity)
                .HasMaxLength(20)
                .HasColumnName("rarity");
            entity.Property(e => e.RequiredLevel)
                .HasDefaultValue((short)1)
                .HasColumnName("required_level");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Item).WithOne(p => p.Armor)
                .HasForeignKey<Armor>(d => d.ItemId)
                .HasConstraintName("fk_armors_item_id");
        });

        modelBuilder.Entity<Character>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("characters_pkey");

            entity.ToTable("characters");

            entity.HasIndex(e => e.Code, "uq_characters_code").IsUnique();

            entity.HasIndex(e => e.Name, "uq_characters_name").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Attack).HasColumnName("attack");
            entity.Property(e => e.AttackSpeed)
                .HasPrecision(5, 2)
                .HasColumnName("attack_speed");
            entity.Property(e => e.ClassName)
                .HasMaxLength(30)
                .HasColumnName("class_name");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CriticalDamage)
                .HasPrecision(6, 2)
                .HasColumnName("critical_damage");
            entity.Property(e => e.CriticalRate)
                .HasPrecision(5, 2)
                .HasColumnName("critical_rate");
            entity.Property(e => e.Defense).HasColumnName("defense");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Hp).HasColumnName("hp");
            entity.Property(e => e.ImageUrl).HasColumnName("image_url");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Mana).HasColumnName("mana");
            entity.Property(e => e.ManaGen)
                .HasDefaultValue(0)
                .HasColumnName("mana_gen");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Speed).HasColumnName("speed");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Consumable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("consumables_pkey");

            entity.ToTable("consumables");

            entity.HasIndex(e => e.ItemId, "uq_consumables_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AttackBuffPercent)
                .HasPrecision(5, 2)
                .HasColumnName("attack_buff_percent");
            entity.Property(e => e.AttackSpeedBuffPercent)
                .HasPrecision(5, 2)
                .HasColumnName("attack_speed_buff_percent");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CriticalDamageBuffPercent)
                .HasPrecision(5, 2)
                .HasColumnName("critical_damage_buff_percent");
            entity.Property(e => e.CriticalRateBuffPercent)
                .HasPrecision(5, 2)
                .HasColumnName("critical_rate_buff_percent");
            entity.Property(e => e.DefenseBuffPercent)
                .HasPrecision(5, 2)
                .HasColumnName("defense_buff_percent");
            entity.Property(e => e.DurationSeconds)
                .HasDefaultValue(0)
                .HasColumnName("duration_seconds");
            entity.Property(e => e.EffectDescription).HasColumnName("effect_description");
            entity.Property(e => e.HpBuffPercent)
                .HasPrecision(5, 2)
                .HasColumnName("hp_buff_percent");
            entity.Property(e => e.HpRestore)
                .HasDefaultValue(0)
                .HasColumnName("hp_restore");
            entity.Property(e => e.HpRestorePercent)
                .HasPrecision(5, 2)
                .HasColumnName("hp_restore_percent");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ManaBuffPercent)
                .HasPrecision(5, 2)
                .HasColumnName("mana_buff_percent");
            entity.Property(e => e.ManaRestore)
                .HasDefaultValue(0)
                .HasColumnName("mana_restore");
            entity.Property(e => e.ManaRestorePercent)
                .HasPrecision(5, 2)
                .HasColumnName("mana_restore_percent");
            entity.Property(e => e.SpeedBuffPercent)
                .HasPrecision(5, 2)
                .HasColumnName("speed_buff_percent");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Item).WithOne(p => p.Consumable)
                .HasForeignKey<Consumable>(d => d.ItemId)
                .HasConstraintName("fk_consumables_item_id");
        });

        modelBuilder.Entity<CraftingRecipe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("crafting_recipes_pkey");

            entity.ToTable("crafting_recipes");

            entity.HasIndex(e => e.ResultItemId, "idx_crafting_recipes_result_item_id");

            entity.HasIndex(e => e.Code, "uq_crafting_recipes_code").IsUnique();

            entity.HasIndex(e => e.Name, "uq_crafting_recipes_name").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CraftType)
                .HasMaxLength(20)
                .HasColumnName("craft_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.GoldCost)
                .HasDefaultValue(0)
                .HasColumnName("gold_cost");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.ResultItemId).HasColumnName("result_item_id");
            entity.Property(e => e.ResultQuantity)
                .HasDefaultValue(1)
                .HasColumnName("result_quantity");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.ResultItem).WithMany(p => p.CraftingRecipes)
                .HasForeignKey(d => d.ResultItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_crafting_recipes_result_item_id");
        });

        modelBuilder.Entity<Enemy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("enemies_pkey");

            entity.ToTable("enemies");

            entity.HasIndex(e => e.Code, "uq_enemies_code").IsUnique();

            entity.HasIndex(e => e.MapId, "uq_enemies_map_id_boss")
                .IsUnique()
                .HasFilter("((enemy_type)::text = 'BOSS'::text)");

            entity.HasIndex(e => new { e.MapId, e.Name }, "uq_enemies_map_id_name").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Attack).HasColumnName("attack");
            entity.Property(e => e.AttackSpeed)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("1.00")
                .HasColumnName("attack_speed");
            entity.Property(e => e.Behavior).HasColumnName("behavior");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Defense).HasColumnName("defense");
            entity.Property(e => e.Element)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PHYSICAL'::character varying")
                .HasColumnName("element");
            entity.Property(e => e.ElementResistance)
                .HasDefaultValue((short)0)
                .HasColumnName("element_resistance");
            entity.Property(e => e.EnemyType)
                .HasMaxLength(20)
                .HasDefaultValueSql("'MOB'::character varying")
                .HasColumnName("enemy_type");
            entity.Property(e => e.Hp).HasColumnName("hp");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.MapId).HasColumnName("map_id");
            entity.Property(e => e.MovementSpeed).HasColumnName("movement_speed");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Map).WithOne(p => p.Enemy)
                .HasForeignKey<Enemy>(d => d.MapId)
                .HasConstraintName("fk_enemies_map_id");
        });

        modelBuilder.Entity<EnemyDrop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("enemy_drops_pkey");

            entity.ToTable("enemy_drops");

            entity.HasIndex(e => e.EnemyId, "uq_enemy_drops_enemy_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EnemyId).HasColumnName("enemy_id");
            entity.Property(e => e.ExpAmount)
                .HasDefaultValue(0)
                .HasColumnName("exp_amount");
            entity.Property(e => e.GoldAmount)
                .HasDefaultValue(0)
                .HasColumnName("gold_amount");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Enemy).WithOne(p => p.EnemyDrop)
                .HasForeignKey<EnemyDrop>(d => d.EnemyId)
                .HasConstraintName("fk_enemy_drops_enemy_id");
        });

        modelBuilder.Entity<EnemyDropItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("enemy_drop_items_pkey");

            entity.ToTable("enemy_drop_items");

            entity.HasIndex(e => e.ItemId, "idx_enemy_drop_items_item_id");

            entity.HasIndex(e => new { e.EnemyDropId, e.ItemId }, "uq_enemy_drop_items_enemy_drop_id_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DropChance)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("100")
                .HasColumnName("drop_chance");
            entity.Property(e => e.EnemyDropId).HasColumnName("enemy_drop_id");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.EnemyDrop).WithMany(p => p.EnemyDropItems)
                .HasForeignKey(d => d.EnemyDropId)
                .HasConstraintName("fk_enemy_drop_items_enemy_drop_id");

            entity.HasOne(d => d.Item).WithMany(p => p.EnemyDropItems)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_enemy_drop_items_item_id");
        });

        modelBuilder.Entity<FlywaySchemaHistory>(entity =>
        {
            entity.HasKey(e => e.InstalledRank).HasName("flyway_schema_history_pk");

            entity.ToTable("flyway_schema_history");

            entity.HasIndex(e => e.Success, "flyway_schema_history_s_idx");

            entity.Property(e => e.InstalledRank)
                .ValueGeneratedNever()
                .HasColumnName("installed_rank");
            entity.Property(e => e.Checksum).HasColumnName("checksum");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .HasColumnName("description");
            entity.Property(e => e.ExecutionTime).HasColumnName("execution_time");
            entity.Property(e => e.InstalledBy)
                .HasMaxLength(100)
                .HasColumnName("installed_by");
            entity.Property(e => e.InstalledOn)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("installed_on");
            entity.Property(e => e.Script)
                .HasMaxLength(1000)
                .HasColumnName("script");
            entity.Property(e => e.Success).HasColumnName("success");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .HasColumnName("type");
            entity.Property(e => e.Version)
                .HasMaxLength(50)
                .HasColumnName("version");
        });

        modelBuilder.Entity<GameVersion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("game_versions_pkey");

            entity.ToTable("game_versions");

            entity.HasIndex(e => e.Version, "uq_game_versions_version").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ReleaseNotes).HasColumnName("release_notes");
            entity.Property(e => e.ReleasedAt).HasColumnName("released_at");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.Version)
                .HasMaxLength(50)
                .HasColumnName("version");
        });

        modelBuilder.Entity<Guide>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("guides_pkey");

            entity.ToTable("guides");

            entity.HasIndex(e => e.AuthorId, "idx_guides_author_id");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Author).WithMany(p => p.Guides)
                .HasForeignKey(d => d.AuthorId)
                .HasConstraintName("fk_guides_author_id");
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("items_pkey");

            entity.ToTable("items");

            entity.HasIndex(e => e.Code, "uq_items_code").IsUnique();

            entity.HasIndex(e => e.Name, "uq_items_name").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.BuyPrice)
                .HasDefaultValue(0)
                .HasColumnName("buy_price");
            entity.Property(e => e.Category)
                .HasMaxLength(20)
                .HasColumnName("category");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ImageUrl).HasColumnName("image_url");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsNpcSellable)
                .HasDefaultValue(false)
                .HasColumnName("is_npc_sellable");
            entity.Property(e => e.IsSellable)
                .HasDefaultValue(true)
                .HasColumnName("is_sellable");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SellPrice)
                .HasDefaultValue(0)
                .HasColumnName("sell_price");
            entity.Property(e => e.SoldByNpcId).HasColumnName("sold_by_npc_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.SoldByNpc).WithMany(p => p.Items)
                .HasForeignKey(d => d.SoldByNpcId)
                .HasConstraintName("fk_items_sold_by_npc_id");
        });

        modelBuilder.Entity<Map>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maps_pkey");

            entity.ToTable("maps");

            entity.HasIndex(e => e.Code, "uq_maps_code").IsUnique();

            entity.HasIndex(e => e.Name, "uq_maps_name").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ChapterNo).HasColumnName("chapter_no");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SortOrder)
                .HasDefaultValue(0)
                .HasColumnName("sort_order");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<News>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("news_pkey");

            entity.ToTable("news");

            entity.HasIndex(e => e.AuthorId, "idx_news_author_id");

            entity.HasIndex(e => e.GameVersionId, "idx_news_game_version_id");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.GameVersionId).HasColumnName("game_version_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Author).WithMany(p => p.News)
                .HasForeignKey(d => d.AuthorId)
                .HasConstraintName("fk_news_author_id");

            entity.HasOne(d => d.GameVersion).WithMany(p => p.News)
                .HasForeignKey(d => d.GameVersionId)
                .HasConstraintName("fk_news_game_version_id");
        });

        modelBuilder.Entity<Npc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("npcs_pkey");

            entity.ToTable("npcs");

            entity.HasIndex(e => e.Code, "uq_npcs_code").IsUnique();

            entity.HasIndex(e => new { e.SceneId, e.Name }, "uq_npcs_scene_id_name").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DefaultDialogue).HasColumnName("default_dialogue");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Role)
                .HasMaxLength(100)
                .HasColumnName("role");
            entity.Property(e => e.SceneId).HasColumnName("scene_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Scene).WithMany(p => p.Npcs)
                .HasForeignKey(d => d.SceneId)
                .HasConstraintName("fk_npcs_scene_id");
        });

        modelBuilder.Entity<PlayerArmor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("player_armors_pkey");

            entity.ToTable("player_armors");

            entity.HasIndex(e => e.PlayerItemId, "uq_player_armors_player_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsEquipped)
                .HasDefaultValue(false)
                .HasColumnName("is_equipped");
            entity.Property(e => e.PlayerItemId).HasColumnName("player_item_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.PlayerItem).WithOne(p => p.PlayerArmor)
                .HasForeignKey<PlayerArmor>(d => d.PlayerItemId)
                .HasConstraintName("fk_player_armors_player_item_id");
        });

        modelBuilder.Entity<PlayerCharacter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("player_characters_pkey");

            entity.ToTable("player_characters");

            entity.HasIndex(e => e.CharacterId, "idx_player_characters_character_id");

            entity.HasIndex(e => e.PlayerSaveId, "uq_player_characters_player_save_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CharacterId).HasColumnName("character_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CurrentExp)
                .HasDefaultValue(0)
                .HasColumnName("current_exp");
            entity.Property(e => e.CurrentHp).HasColumnName("current_hp");
            entity.Property(e => e.CurrentMana).HasColumnName("current_mana");
            entity.Property(e => e.CurrentSceneName)
                .HasMaxLength(100)
                .HasColumnName("current_scene_name");
            entity.Property(e => e.Gold)
                .HasDefaultValue(0)
                .HasColumnName("gold");
            entity.Property(e => e.IsBadEndLocked)
                .HasDefaultValue(false)
                .HasColumnName("is_bad_end_locked");
            entity.Property(e => e.Level)
                .HasDefaultValue(1)
                .HasColumnName("level");
            entity.Property(e => e.LivesRemaining)
                .HasDefaultValue((short)3)
                .HasColumnName("lives_remaining");
            entity.Property(e => e.NgPlusCycle)
                .HasDefaultValue((short)0)
                .HasColumnName("ng_plus_cycle");
            entity.Property(e => e.PlayTimeSeconds)
                .HasDefaultValue(0)
                .HasColumnName("play_time_seconds");
            entity.Property(e => e.PlayerSaveId).HasColumnName("player_save_id");
            entity.Property(e => e.PositionX).HasColumnName("position_x");
            entity.Property(e => e.PositionY).HasColumnName("position_y");
            entity.Property(e => e.SpawnPointId)
                .HasMaxLength(100)
                .HasColumnName("spawn_point_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Character).WithMany(p => p.PlayerCharacters)
                .HasForeignKey(d => d.CharacterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_player_characters_character_id");

            entity.HasOne(d => d.PlayerSave).WithOne(p => p.PlayerCharacter)
                .HasForeignKey<PlayerCharacter>(d => d.PlayerSaveId)
                .HasConstraintName("fk_player_characters_player_save_id");
        });

        modelBuilder.Entity<PlayerConsumable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("player_consumables_pkey");

            entity.ToTable("player_consumables");

            entity.HasIndex(e => e.PlayerItemId, "uq_player_consumables_player_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EquippedSlot).HasColumnName("equipped_slot");
            entity.Property(e => e.PlayerItemId).HasColumnName("player_item_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.PlayerItem).WithOne(p => p.PlayerConsumable)
                .HasForeignKey<PlayerConsumable>(d => d.PlayerItemId)
                .HasConstraintName("fk_player_consumables_player_item_id");
        });

        modelBuilder.Entity<PlayerItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("player_items_pkey");

            entity.ToTable("player_items");

            entity.HasIndex(e => e.ItemId, "idx_player_items_item_id");

            entity.HasIndex(e => new { e.PlayerCharacterId, e.ItemId }, "uq_player_items_player_character_id_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.PlayerCharacterId).HasColumnName("player_character_id");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Item).WithMany(p => p.PlayerItems)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_player_items_item_id");

            entity.HasOne(d => d.PlayerCharacter).WithMany(p => p.PlayerItems)
                .HasForeignKey(d => d.PlayerCharacterId)
                .HasConstraintName("fk_player_items_player_character_id");
        });

        modelBuilder.Entity<PlayerQuest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("player_quests_pkey");

            entity.ToTable("player_quests");

            entity.HasIndex(e => e.QuestId, "idx_player_quests_quest_id");

            entity.HasIndex(e => new { e.SaveSlotId, e.QuestId }, "uq_player_quests_save_slot_id_quest_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CompletedAt).HasColumnName("completed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsPinned)
                .HasDefaultValue(false)
                .HasColumnName("is_pinned");
            entity.Property(e => e.QuestId).HasColumnName("quest_id");
            entity.Property(e => e.SaveSlotId).HasColumnName("save_slot_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'IN_PROGRESS'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Quest).WithMany(p => p.PlayerQuests)
                .HasForeignKey(d => d.QuestId)
                .HasConstraintName("fk_player_quests_quest_id");

            entity.HasOne(d => d.SaveSlot).WithMany(p => p.PlayerQuests)
                .HasForeignKey(d => d.SaveSlotId)
                .HasConstraintName("fk_player_quests_save_slot_id");
        });

        modelBuilder.Entity<PlayerQuestObjective>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("player_quest_objectives_pkey");

            entity.ToTable("player_quest_objectives");

            entity.HasIndex(e => e.QuestObjectiveId, "idx_player_quest_objectives_quest_objective_id");

            entity.HasIndex(e => new { e.PlayerQuestId, e.QuestObjectiveId }, "uq_player_quest_objectives_player_quest_id_objective_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CompletedAt).HasColumnName("completed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CurrentQuantity)
                .HasDefaultValue(0)
                .HasColumnName("current_quantity");
            entity.Property(e => e.IsCompleted)
                .HasDefaultValue(false)
                .HasColumnName("is_completed");
            entity.Property(e => e.PlayerQuestId).HasColumnName("player_quest_id");
            entity.Property(e => e.QuestObjectiveId).HasColumnName("quest_objective_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.PlayerQuest).WithMany(p => p.PlayerQuestObjectives)
                .HasForeignKey(d => d.PlayerQuestId)
                .HasConstraintName("fk_player_quest_objectives_player_quest_id");

            entity.HasOne(d => d.QuestObjective).WithMany(p => p.PlayerQuestObjectives)
                .HasForeignKey(d => d.QuestObjectiveId)
                .HasConstraintName("fk_player_quest_objectives_quest_objective_id");
        });

        modelBuilder.Entity<PlayerSafe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("player_saves_pkey");

            entity.ToTable("player_saves");

            entity.HasIndex(e => e.SaveSlotId, "idx_player_saves_save_slot_id");

            entity.HasIndex(e => e.UserId, "idx_player_saves_user_id");

            entity.HasIndex(e => new { e.SaveSlotId, e.UserId }, "uq_player_saves_save_slot_id_user_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.SaveSlotId).HasColumnName("save_slot_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.SaveSlot).WithMany(p => p.PlayerSaves)
                .HasForeignKey(d => d.SaveSlotId)
                .HasConstraintName("fk_player_saves_save_slot_id");

            entity.HasOne(d => d.User).WithMany(p => p.PlayerSaves)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_player_saves_user_id");
        });

        modelBuilder.Entity<PlayerSkill>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("player_skills_pkey");

            entity.ToTable("player_skills");

            entity.HasIndex(e => e.SkillId, "idx_player_skills_skill_id");

            entity.HasIndex(e => new { e.PlayerCharacterId, e.EquippedSlot }, "uq_player_skills_equipped_slot")
                .IsUnique()
                .HasFilter("(equipped_slot IS NOT NULL)");

            entity.HasIndex(e => new { e.PlayerCharacterId, e.SkillId }, "uq_player_skills_player_character_id_skill_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EquippedSlot).HasColumnName("equipped_slot");
            entity.Property(e => e.PlayerCharacterId).HasColumnName("player_character_id");
            entity.Property(e => e.SkillId).HasColumnName("skill_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.PlayerCharacter).WithMany(p => p.PlayerSkills)
                .HasForeignKey(d => d.PlayerCharacterId)
                .HasConstraintName("fk_player_skills_player_character_id");

            entity.HasOne(d => d.Skill).WithMany(p => p.PlayerSkills)
                .HasForeignKey(d => d.SkillId)
                .HasConstraintName("fk_player_skills_skill_id");
        });

        modelBuilder.Entity<PlayerWeapon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("player_weapons_pkey");

            entity.ToTable("player_weapons");

            entity.HasIndex(e => e.PlayerItemId, "uq_player_weapons_player_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsEquipped)
                .HasDefaultValue(false)
                .HasColumnName("is_equipped");
            entity.Property(e => e.PlayerItemId).HasColumnName("player_item_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.PlayerItem).WithOne(p => p.PlayerWeapon)
                .HasForeignKey<PlayerWeapon>(d => d.PlayerItemId)
                .HasConstraintName("fk_player_weapons_player_item_id");
        });

        modelBuilder.Entity<Portal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("portal_pkey");

            entity.ToTable("portal");

            entity.HasIndex(e => e.FromSceneId, "idx_portal_from_scene_id");

            entity.HasIndex(e => e.ToSceneId, "idx_portal_to_scene_id");

            entity.HasIndex(e => e.Code, "uq_portal_code").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.FromSceneId).HasColumnName("from_scene_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SortOrder)
                .HasDefaultValue(0)
                .HasColumnName("sort_order");
            entity.Property(e => e.ToPositionX).HasColumnName("to_position_x");
            entity.Property(e => e.ToPositionY).HasColumnName("to_position_y");
            entity.Property(e => e.ToSceneId).HasColumnName("to_scene_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.FromScene).WithMany(p => p.PortalFromScenes)
                .HasForeignKey(d => d.FromSceneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_portal_from_scene_id");

            entity.HasOne(d => d.ToScene).WithMany(p => p.PortalToScenes)
                .HasForeignKey(d => d.ToSceneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_portal_to_scene_id");
        });

        modelBuilder.Entity<Quest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("quests_pkey");

            entity.ToTable("quests");

            entity.HasIndex(e => e.Code, "uq_quests_code").IsUnique();

            entity.HasIndex(e => e.Name, "uq_quests_name").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ExpReward)
                .HasDefaultValue(0)
                .HasColumnName("exp_reward");
            entity.Property(e => e.GoldReward)
                .HasDefaultValue(0)
                .HasColumnName("gold_reward");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.NpcGiverId).HasColumnName("npc_giver_id");
            entity.Property(e => e.QuestType)
                .HasMaxLength(20)
                .HasColumnName("quest_type");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.NpcGiver).WithMany(p => p.Quests)
                .HasForeignKey(d => d.NpcGiverId)
                .HasConstraintName("fk_quests_npc_giver_id");
        });

        modelBuilder.Entity<QuestObjective>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("quest_objectives_pkey");

            entity.ToTable("quest_objectives");

            entity.HasIndex(e => e.QuestId, "idx_quest_objectives_quest_id");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.QuestId).HasColumnName("quest_id");
            entity.Property(e => e.SortOrder)
                .HasDefaultValue((short)1)
                .HasColumnName("sort_order");
            entity.Property(e => e.TargetEnemyId).HasColumnName("target_enemy_id");
            entity.Property(e => e.TargetItemId).HasColumnName("target_item_id");
            entity.Property(e => e.TargetNpcId).HasColumnName("target_npc_id");
            entity.Property(e => e.TargetQuantity)
                .HasDefaultValue(1)
                .HasColumnName("target_quantity");
            entity.Property(e => e.TargetSceneId).HasColumnName("target_scene_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Quest).WithMany(p => p.QuestObjectives)
                .HasForeignKey(d => d.QuestId)
                .HasConstraintName("fk_quest_objectives_quest_id");

            entity.HasOne(d => d.TargetEnemy).WithMany(p => p.QuestObjectives)
                .HasForeignKey(d => d.TargetEnemyId)
                .HasConstraintName("fk_quest_objectives_target_enemy_id");

            entity.HasOne(d => d.TargetItem).WithMany(p => p.QuestObjectives)
                .HasForeignKey(d => d.TargetItemId)
                .HasConstraintName("fk_quest_objectives_target_item_id");

            entity.HasOne(d => d.TargetNpc).WithMany(p => p.QuestObjectives)
                .HasForeignKey(d => d.TargetNpcId)
                .HasConstraintName("fk_quest_objectives_target_npc_id");

            entity.HasOne(d => d.TargetScene).WithMany(p => p.QuestObjectives)
                .HasForeignKey(d => d.TargetSceneId)
                .HasConstraintName("fk_quest_objectives_target_scene_id");
        });

        modelBuilder.Entity<QuestReward>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("quest_rewards_pkey");

            entity.ToTable("quest_rewards");

            entity.HasIndex(e => e.ItemId, "idx_quest_rewards_item_id");

            entity.HasIndex(e => new { e.QuestId, e.ItemId }, "uq_quest_rewards_quest_id_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");
            entity.Property(e => e.QuestId).HasColumnName("quest_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Item).WithMany(p => p.QuestRewards)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_quest_rewards_item_id");

            entity.HasOne(d => d.Quest).WithMany(p => p.QuestRewards)
                .HasForeignKey(d => d.QuestId)
                .HasConstraintName("fk_quest_rewards_quest_id");
        });

        modelBuilder.Entity<RecipeItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("recipe_items_pkey");

            entity.ToTable("recipe_items");

            entity.HasIndex(e => e.ItemId, "idx_recipe_items_item_id");

            entity.HasIndex(e => new { e.CraftingRecipeId, e.ItemId }, "uq_recipe_items_crafting_recipe_id_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CraftingRecipeId).HasColumnName("crafting_recipe_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.CraftingRecipe).WithMany(p => p.RecipeItems)
                .HasForeignKey(d => d.CraftingRecipeId)
                .HasConstraintName("fk_recipe_items_crafting_recipe_id");

            entity.HasOne(d => d.Item).WithMany(p => p.RecipeItems)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_recipe_items_item_id");
        });

        modelBuilder.Entity<SaveSlot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("save_slots_pkey");

            entity.ToTable("save_slots");

            entity.HasIndex(e => new { e.UserId, e.SlotIndex }, "uq_save_slots_user_id_slot_index").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CharacterId).HasColumnName("character_id");
            entity.Property(e => e.Coins)
                .HasDefaultValue(0)
                .HasColumnName("coins");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CurrentAttack).HasColumnName("current_attack");
            entity.Property(e => e.CurrentDefense).HasColumnName("current_defense");
            entity.Property(e => e.CurrentHp).HasColumnName("current_hp");
            entity.Property(e => e.CurrentMana).HasColumnName("current_mana");
            entity.Property(e => e.Level)
                .HasDefaultValue(1)
                .HasColumnName("level");
            entity.Property(e => e.Payload)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("payload");
            entity.Property(e => e.PlayTimeSeconds)
                .HasDefaultValue(0)
                .HasColumnName("play_time_seconds");
            entity.Property(e => e.SaveName)
                .HasMaxLength(100)
                .HasColumnName("save_name");
            entity.Property(e => e.SlotIndex).HasColumnName("slot_index");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Character).WithMany(p => p.SaveSlots)
                .HasForeignKey(d => d.CharacterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_save_slots_character_id");

            entity.HasOne(d => d.User).WithMany(p => p.SaveSlots)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_save_slots_user_id");
        });

        modelBuilder.Entity<SaveSlot1>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("save_slot_pkey");

            entity.ToTable("save_slot");

            entity.HasIndex(e => new { e.UserId, e.SlotIndex }, "uq_save_slot_user_id_slot_index").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.SaveName)
                .HasMaxLength(100)
                .HasColumnName("save_name");
            entity.Property(e => e.SlotIndex).HasColumnName("slot_index");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.SaveSlot1s)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_save_slot_user_id");
        });

        modelBuilder.Entity<Scene>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("scenes_pkey");

            entity.ToTable("scenes");

            entity.HasIndex(e => e.Code, "uq_scenes_code").IsUnique();

            entity.HasIndex(e => new { e.MapId, e.Name }, "uq_scenes_map_id_name").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.MapId).HasColumnName("map_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SceneType)
                .HasMaxLength(30)
                .HasColumnName("scene_type");
            entity.Property(e => e.SortOrder)
                .HasDefaultValue(0)
                .HasColumnName("sort_order");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Map).WithMany(p => p.Scenes)
                .HasForeignKey(d => d.MapId)
                .HasConstraintName("fk_scenes_map_id");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("skills_pkey");

            entity.ToTable("skills");

            entity.HasIndex(e => new { e.CharacterId, e.Name }, "uq_skills_character_id_name").IsUnique();

            entity.HasIndex(e => e.Code, "uq_skills_code").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CharacterId).HasColumnName("character_id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CooldownSeconds)
                .HasPrecision(5, 2)
                .HasColumnName("cooldown_seconds");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DamageMultiplier)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("1.00")
                .HasColumnName("damage_multiplier");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Element)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PHYSICAL'::character varying")
                .HasColumnName("element");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ManaCost)
                .HasDefaultValue(0)
                .HasColumnName("mana_cost");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Character).WithMany(p => p.Skills)
                .HasForeignKey(d => d.CharacterId)
                .HasConstraintName("fk_skills_character_id");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Id, "idx_users_active_id").HasFilter("(is_active = true)");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.BestClearTimeSeconds).HasColumnName("best_clear_time_seconds");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.HighestNgPlusCycle)
                .HasDefaultValue((short)0)
                .HasColumnName("highest_ng_plus_cycle");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LastLoginAt).HasColumnName("last_login_at");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PLAYER'::character varying")
                .HasColumnName("role");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(32)
                .HasColumnName("username");
        });

        modelBuilder.Entity<Weapon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("weapons_pkey");

            entity.ToTable("weapons");

            entity.HasIndex(e => e.ItemId, "uq_weapons_item_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AttackBonus)
                .HasDefaultValue(0)
                .HasColumnName("attack_bonus");
            entity.Property(e => e.AttackRange)
                .HasPrecision(5, 2)
                .HasColumnName("attack_range");
            entity.Property(e => e.AttackSpeedBonus)
                .HasPrecision(5, 2)
                .HasColumnName("attack_speed_bonus");
            entity.Property(e => e.ClassName)
                .HasMaxLength(20)
                .HasColumnName("class_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CriticalDamageBonus)
                .HasPrecision(6, 2)
                .HasColumnName("critical_damage_bonus");
            entity.Property(e => e.CriticalRateBonus)
                .HasPrecision(5, 2)
                .HasColumnName("critical_rate_bonus");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.ManaBonus)
                .HasDefaultValue(0)
                .HasColumnName("mana_bonus");
            entity.Property(e => e.ManaRegenBonus)
                .HasPrecision(5, 2)
                .HasColumnName("mana_regen_bonus");
            entity.Property(e => e.PassiveEffect).HasColumnName("passive_effect");
            entity.Property(e => e.Rarity)
                .HasMaxLength(20)
                .HasColumnName("rarity");
            entity.Property(e => e.RequiredLevel)
                .HasDefaultValue((short)1)
                .HasColumnName("required_level");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Item).WithOne(p => p.Weapon)
                .HasForeignKey<Weapon>(d => d.ItemId)
                .HasConstraintName("fk_weapons_item_id");
        });

        modelBuilder.Entity<WorldChapterProgress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("world_chapter_progress_pkey");

            entity.ToTable("world_chapter_progress");

            entity.HasIndex(e => e.BossEnemyId, "idx_world_chapter_progress_boss_enemy_id");

            entity.HasIndex(e => e.MapId, "idx_world_chapter_progress_map_id");

            entity.HasIndex(e => e.RuneItemId, "idx_world_chapter_progress_rune_item_id");

            entity.HasIndex(e => new { e.SaveSlotId, e.MapId }, "uq_world_chapter_progress_save_slot_id_map_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.BossDefeatedAt).HasColumnName("boss_defeated_at");
            entity.Property(e => e.BossEnemyId).HasColumnName("boss_enemy_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.MapId).HasColumnName("map_id");
            entity.Property(e => e.RuneCollectedAt).HasColumnName("rune_collected_at");
            entity.Property(e => e.RuneItemId).HasColumnName("rune_item_id");
            entity.Property(e => e.SaveSlotId).HasColumnName("save_slot_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.BossEnemy).WithMany(p => p.WorldChapterProgresses)
                .HasForeignKey(d => d.BossEnemyId)
                .HasConstraintName("fk_world_chapter_progress_boss_enemy_id");

            entity.HasOne(d => d.Map).WithMany(p => p.WorldChapterProgresses)
                .HasForeignKey(d => d.MapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_world_chapter_progress_map_id");

            entity.HasOne(d => d.RuneItem).WithMany(p => p.WorldChapterProgresses)
                .HasForeignKey(d => d.RuneItemId)
                .HasConstraintName("fk_world_chapter_progress_rune_item_id");

            entity.HasOne(d => d.SaveSlot).WithMany(p => p.WorldChapterProgresses)
                .HasForeignKey(d => d.SaveSlotId)
                .HasConstraintName("fk_world_chapter_progress_save_slot_id");
        });

        modelBuilder.Entity<WorldPortalUnlock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("world_portal_unlock_pkey");

            entity.ToTable("world_portal_unlock");

            entity.HasIndex(e => e.PortalId, "idx_world_portal_unlock_portal_id");

            entity.HasIndex(e => new { e.SaveSlotId, e.PortalId }, "uq_world_portal_unlock_save_slot_id_portal_id").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.PortalId).HasColumnName("portal_id");
            entity.Property(e => e.SaveSlotId).HasColumnName("save_slot_id");
            entity.Property(e => e.UnlockedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("unlocked_at");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Portal).WithMany(p => p.WorldPortalUnlocks)
                .HasForeignKey(d => d.PortalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_world_portal_unlock_portal_id");

            entity.HasOne(d => d.SaveSlot).WithMany(p => p.WorldPortalUnlocks)
                .HasForeignKey(d => d.SaveSlotId)
                .HasConstraintName("fk_world_portal_unlock_save_slot_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
