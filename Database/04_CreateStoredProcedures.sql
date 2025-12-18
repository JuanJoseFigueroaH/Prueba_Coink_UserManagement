

CREATE OR REPLACE PROCEDURE sp_register_user(
    p_name VARCHAR(200),
    p_phone VARCHAR(20),
    p_country_id INTEGER,
    p_state_id INTEGER,
    p_city_id INTEGER,
    p_address VARCHAR(500),
    INOUT p_user_id INTEGER,
    INOUT p_mensaje VARCHAR(500),
    INOUT p_codigo_resultado INTEGER
)
LANGUAGE plpgsql
AS $$
BEGIN

    IF p_name IS NULL OR TRIM(p_name) = '' THEN
        p_user_id := 0;
        p_mensaje := 'El name es obligatorio';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF p_phone IS NULL OR TRIM(p_phone) = '' THEN
        p_user_id := 0;
        p_mensaje := 'El teléfono es obligatorio';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF p_address IS NULL OR TRIM(p_address) = '' THEN
        p_user_id := 0;
        p_mensaje := 'La dirección es obligatoria';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM country WHERE country_id = p_country_id AND active = TRUE) THEN
        p_user_id := 0;
        p_mensaje := 'El país especificado no existe o no está active';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM state 
        WHERE state_id = p_state_id 
        AND country_id = p_country_id 
        AND active = TRUE
    ) THEN
        p_user_id := 0;
        p_mensaje := 'El state especificado no existe, no está active o no pertenece al país seleccionado';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM city 
        WHERE city_id = p_city_id 
        AND state_id = p_state_id 
        AND active = TRUE
    ) THEN
        p_user_id := 0;
        p_mensaje := 'El city especificado no existe, no está active o no pertenece al state seleccionado';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    INSERT INTO "user" (name, phone, country_id, state_id, city_id, address)
    VALUES (p_name, p_phone, p_country_id, p_state_id, p_city_id, p_address)
    RETURNING user_id INTO p_user_id;

    p_mensaje := 'user registrado exitosamente';
    p_codigo_resultado := 200;
END;
$$;


CREATE OR REPLACE PROCEDURE sp_get_user_by_id(
    p_user_id INTEGER,
    INOUT p_cursor REFCURSOR
)
LANGUAGE plpgsql
AS $$
BEGIN
    OPEN p_cursor FOR
    SELECT 
        u.user_id,
        u.name,
        u.phone,
        u.country_id,
        p.country_name,
        u.state_id,
        d.state_name,
        u.city_id,
        m.city_name,
        u.address,
        u.active,
        u.created_at,
        u.updated_at
    FROM "user" u
    INNER JOIN country p ON u.country_id = p.country_id
    INNER JOIN state d ON u.state_id = d.state_id
    INNER JOIN city m ON u.city_id = m.city_id
    WHERE u.user_id = p_user_id;
END;
$$;


CREATE OR REPLACE PROCEDURE sp_get_all_users(
    INOUT p_cursor REFCURSOR
)
LANGUAGE plpgsql
AS $$
BEGIN
    OPEN p_cursor FOR
    SELECT 
        u.user_id,
        u.name,
        u.phone,
        u.country_id,
        p.country_name,
        u.state_id,
        d.state_name,
        u.city_id,
        m.city_name,
        u.address,
        u.active,
        u.created_at,
        u.updated_at
    FROM "user" u
    INNER JOIN country p ON u.country_id = p.country_id
    INNER JOIN state d ON u.state_id = d.state_id
    INNER JOIN city m ON u.city_id = m.city_id
    WHERE u.active = TRUE
    ORDER BY u.created_at DESC;
END;
$$;


CREATE OR REPLACE PROCEDURE sp_get_countries(
    INOUT p_cursor REFCURSOR
)
LANGUAGE plpgsql
AS $$
BEGIN
    OPEN p_cursor FOR
    SELECT p.country_id, p.country_name, p.iso_code
    FROM country p
    WHERE p.active = TRUE
    ORDER BY p.country_name;
END;
$$;


CREATE OR REPLACE PROCEDURE sp_get_states_by_country(
    p_country_id INTEGER,
    INOUT p_cursor REFCURSOR
)
LANGUAGE plpgsql
AS $$
BEGIN
    OPEN p_cursor FOR
    SELECT d.state_id, d.state_name, d.state_code
    FROM state d
    WHERE d.country_id = p_country_id AND d.active = TRUE
    ORDER BY d.state_name;
END;
$$;


CREATE OR REPLACE PROCEDURE sp_get_cities_by_state(
    p_state_id INTEGER,
    INOUT p_cursor REFCURSOR
)
LANGUAGE plpgsql
AS $$
BEGIN
    OPEN p_cursor FOR
    SELECT m.city_id, m.city_name, m.city_code
    FROM city m
    WHERE m.state_id = p_state_id AND m.active = TRUE
    ORDER BY m.city_name;
END;
$$;


CREATE OR REPLACE PROCEDURE sp_update_user(
    p_user_id INTEGER,
    p_name VARCHAR(200),
    p_phone VARCHAR(20),
    p_country_id INTEGER,
    p_state_id INTEGER,
    p_city_id INTEGER,
    p_address VARCHAR(500),
    INOUT p_mensaje VARCHAR(500),
    INOUT p_codigo_resultado INTEGER
)
LANGUAGE plpgsql
AS $$
BEGIN

    IF NOT EXISTS (SELECT 1 FROM "user" WHERE user_id = p_user_id) THEN
        p_mensaje := 'El user no existe';
        p_codigo_resultado := 404;
        RETURN;
    END IF;

    IF p_name IS NULL OR TRIM(p_name) = '' THEN
        p_mensaje := 'El name es obligatorio';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF p_phone IS NULL OR TRIM(p_phone) = '' THEN
        p_mensaje := 'El teléfono es obligatorio';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF p_address IS NULL OR TRIM(p_address) = '' THEN
        p_mensaje := 'La dirección es obligatoria';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM country WHERE country_id = p_country_id AND active = TRUE) THEN
        p_mensaje := 'El país especificado no existe o no está active';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM state 
        WHERE state_id = p_state_id 
        AND country_id = p_country_id 
        AND active = TRUE
    ) THEN
        p_mensaje := 'El state especificado no existe, no está active o no pertenece al país seleccionado';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM city 
        WHERE city_id = p_city_id 
        AND state_id = p_state_id 
        AND active = TRUE
    ) THEN
        p_mensaje := 'El city especificado no existe, no está active o no pertenece al state seleccionado';
        p_codigo_resultado := 400;
        RETURN;
    END IF;

    UPDATE "user"
    SET 
        name = p_name,
        phone = p_phone,
        country_id = p_country_id,
        state_id = p_state_id,
        city_id = p_city_id,
        address = p_address,
        updated_at = CURRENT_TIMESTAMP
    WHERE user_id = p_user_id;

    p_mensaje := 'user actualizado exitosamente';
    p_codigo_resultado := 200;
END;
$$;


CREATE OR REPLACE PROCEDURE sp_delete_user(
    p_user_id INTEGER,
    INOUT p_mensaje VARCHAR(500),
    INOUT p_codigo_resultado INTEGER
)
LANGUAGE plpgsql
AS $$
BEGIN

    IF NOT EXISTS (SELECT 1 FROM "user" WHERE user_id = p_user_id) THEN
        p_mensaje := 'El user no existe';
        p_codigo_resultado := 404;
        RETURN;
    END IF;

    UPDATE "user"
    SET 
        active = FALSE,
        updated_at = CURRENT_TIMESTAMP
    WHERE user_id = p_user_id;

    p_mensaje := 'user eliminado exitosamente';
    p_codigo_resultado := 200;
END;
$$;
