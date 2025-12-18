

CREATE TABLE IF NOT EXISTS country (
    country_id SERIAL PRIMARY KEY,
    country_name VARCHAR(100) NOT NULL UNIQUE,
    iso_code VARCHAR(3) NOT NULL UNIQUE,
    active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

COMMENT ON TABLE country IS 'Tabla paramétrica de países';
COMMENT ON COLUMN country.country_id IS 'Identificador único del país';
COMMENT ON COLUMN country.country_name IS 'name del país';
COMMENT ON COLUMN country.iso_code IS 'Código ISO del país';

CREATE TABLE IF NOT EXISTS state (
    state_id SERIAL PRIMARY KEY,
    country_id INTEGER NOT NULL,
    state_name VARCHAR(100) NOT NULL,
    state_code VARCHAR(10),
    active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_departamento_pais FOREIGN KEY (country_id) 
        REFERENCES country(country_id) ON DELETE CASCADE,
    CONSTRAINT uk_departamento_pais UNIQUE (country_id, state_name)
);

COMMENT ON TABLE state IS 'Tabla paramétrica de departamentos o estados';
COMMENT ON COLUMN state.state_id IS 'Identificador único del state';
COMMENT ON COLUMN state.country_id IS 'Referencia al país';
COMMENT ON COLUMN state.state_name IS 'name del state';

CREATE TABLE IF NOT EXISTS city (
    city_id SERIAL PRIMARY KEY,
    state_id INTEGER NOT NULL,
    city_name VARCHAR(100) NOT NULL,
    city_code VARCHAR(10),
    active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_municipio_departamento FOREIGN KEY (state_id) 
        REFERENCES state(state_id) ON DELETE CASCADE,
    CONSTRAINT uk_municipio_departamento UNIQUE (state_id, city_name)
);

COMMENT ON TABLE city IS 'Tabla paramétrica de municipios o ciudades';
COMMENT ON COLUMN city.city_id IS 'Identificador único del city';
COMMENT ON COLUMN city.state_id IS 'Referencia al state';
COMMENT ON COLUMN city.city_name IS 'name del city';

CREATE TABLE IF NOT EXISTS "user" (
    user_id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    phone VARCHAR(20) NOT NULL,
    country_id INTEGER NOT NULL,
    state_id INTEGER NOT NULL,
    city_id INTEGER NOT NULL,
    address VARCHAR(500) NOT NULL,
    active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_usuario_pais FOREIGN KEY (country_id) 
        REFERENCES country(country_id),
    CONSTRAINT fk_usuario_departamento FOREIGN KEY (state_id) 
        REFERENCES state(state_id),
    CONSTRAINT fk_usuario_municipio FOREIGN KEY (city_id) 
        REFERENCES city(city_id)
);

COMMENT ON TABLE "user" IS 'Tabla principal de usuarios';
COMMENT ON COLUMN "user".user_id IS 'Identificador único del user';
COMMENT ON COLUMN "user".name IS 'name completo del user';
COMMENT ON COLUMN "user".phone IS 'Número de teléfono del user';
COMMENT ON COLUMN "user".address IS 'Dirección completa del user';

CREATE INDEX idx_departamento_pais ON state(country_id);
CREATE INDEX idx_municipio_departamento ON city(state_id);
CREATE INDEX idx_usuario_pais ON "user"(country_id);
CREATE INDEX idx_usuario_departamento ON "user"(state_id);
CREATE INDEX idx_usuario_municipio ON "user"(city_id);
CREATE INDEX idx_usuario_nombre ON "user"(name);
