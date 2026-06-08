DROP TABLE IF EXISTS sys_tenant;
CREATE TABLE sys_tenant(
    id uuid NOT NULL,
    code VARCHAR(50),
    short_name VARCHAR(50),
    full_name VARCHAR(100),
    is_deleted INT,
    PRIMARY KEY (id)
);