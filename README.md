# Sonido

> Tarea 1: Configurar una escena simple en 3D con un objeto cubo que hará de player y varias esferas de color. Agregar un objeto AudioSource desde el menú GameObject → Audio 
Seleccionar un clip de audio en algún paquete de la Asset Store de tu gusto y adjuntarlo a una esfera. El audio se debe reproducir en cuanto se carga la escena y en bucle.

Para el sonido se ha colocado la siguiente pista de audio: https://freesound.org/people/josefpres/sounds/882749/

Se configura con la opción de Play on Awake para que se reproduzca desde el inicio y Loop para reproducir en bucle.
![Audio general](./Media/task1.png)

> Tarea 2: En la escena anterior crea un objeto con una fuente de audio a la que le configures el efecto Doppler elevado y que se mueva al pulsar la tecla m a una velocidad alta. Explica los efectos que produce:
Incrementar el valor del parámetro Spread
Cambiar la configuración de Min Distance y Max Distance
Cambiar la curva de Logarithmic Rollof a Linear Rollof

Para este apartado se ha colocado en una esfera el audio source y se le ha dotado de movimiento en una dirección para que se pueda alejar de la cámara.
Modificando el valor de Spread noto una diferencia espacial del sonido. Parece que en los altavoces cambia la dirección desde la que está sonando el sonido.
Al modificar el valor de Min Distance, la atenuación del sonido al alejarse se produce de manera más tardía cuanto mayor es este valor. En el caso de Max Distance, finaliza la atenuación más rápido cuanto menor sea el valor.
Cambiar la curva de logarítmica a lineal hace que la atenuación que se produce sea mas suave y no suene tan abrupta.

> Tarea 3: Configurar un mezclador de sonidos, aplica a uno de los grupo un filtro de echo y el resto de filtros libre. Configura cada grupo y masteriza el efecto final de los sonidos que estás mezclando. Explica los cambios que has logrado con tu mezclador.

En el mezclador se han creado tres grupos de ejemplo: música, voces y efectos de sonido. A las voces se le ha aplicado el efecto echo simulando que está en un espacio grande. A la música se le ha puesto un filtro lowpass y al ambiente, un SFX Reverb para afinar los diferentes sonidos a la situación.

![Mezclador](./Media/mixer.png)

> Tarea 4: Implementar un script que al pulsar la tecla p accione el movimiento de una esfera en la escena y reproduzca un sonido en bucle hasta que se pulse la tecla s.

```cs
void Update()
{
    if (_moveAndSoundAction.action.WasPressedThisFrame())
    {
        _speed = 10.0f;
        _source.Play();
    }
    if (_stopSoundAction.action.WasPressedThisFrame())
    {
        _speed = 0.0f;
        _source.Stop();
    }

    transform.Translate(_speed * Time.deltaTime, 0, 0);
}
```

En el script, se ha asignado en el editor las acciones correspondientes y la fuente de audio. Para reproducirla, se utiliza `Play()`, mientras que para detenerla por completo, `Stop()`. Para reproducirlo en bucle se activa loop y se desactiva play on awake.

> Tarea 5:  Implementar un script en el que el cubo-player al colisionar con las esferas active un sonido.

Para que colisione el cubo con las esferas hacemos que sean dinámicos. El código de movimiento implica físicas, por lo que se utiliza en el `FixedUpdate()`. Para la colisión y el sonido, el script es:

```cs
void OnCollisionEnter(Collision collision)
{
    if (collision.collider.CompareTag("Sphere"))
    {
        _source.Play();
    }
}
```

Y se le asigna la etiqueta Sphere a las esferas.

> Tarea 6: Modificar el script anterior para que según la velocidad a la que se impacte, el cubo lance un sonido más fuerte o más débil.

```cs
void OnCollisionEnter(Collision collision)
{
    if (collision.collider.CompareTag("Sphere"))
    {
        float volume = collision.relativeVelocity.magnitude / 5.0f;
        _source.volume = volume;
        _source.Play();
    }
}
```

Para utilizar la velocidad en la colisión podemos aprovechar la propiedad relativeVelocity, que indica la diferencia de velocidades a las que se encuentran los objetos al chocar. Esa propiedad la pasamos al volumen de la fuente de audio y el resto del script es exactamente igual.

> Tarea 7: Agregar un sonido de fondo a la escena que se esté reproduciendo continuamente desde que esta se carga. Usar un mezclador para los sonidos.

![Música de fondo](./Media/background_music.png)

Configuramos la fuente de sonido como al principio de la tarea. Esta vez, se añade el output con el mezclador de sonido, dentro del grupo de músicas que habíamos definido anteriormente.

> Tarea 8: Crear un script para simular el sonido que hace el cubo-player cuando está movimiento en contacto con el suelo (mecánica para reproducir sonidos de pasos).

Como estoy usando una caja y no un modelo 3D, no utilizo el animator para indicar los pasos. En este caso, mediante código se comprueba la distancia recorrida desde el último paso. Si supera la distancia del paso, este suena y se vuelve a contabilizar:

```cs
void Update()
{
    _direction = _moveAction.action.ReadValue<Vector2>();
    if (Vector3.Distance(transform.position, _lastStepPosition) > _stepDistance)
    {
        _stepSource.Play();
        _lastStepPosition = transform.position;
    }
}
```

Si se añadiese saltos en el juego, deberían ponerse flags para que no suene mientras está saltando.

> Tarea 9: En la escena de tus ejercicios 2D incorpora efectos de sonido ajustados a los siguientes requisitos:
Crea un grupo SFX en el AudioMixer para eventos:
Movimiento del personaje: Crea sonidos específicos para saltos y aterrizajes.
Interacción y recolección de objetos: Diseña sonido para la recolección de objetos.
Indicadores de salud/vida: Diseña un sonido breve y distintivo para cada cambio en el estado de salud (por ejemplo, ganar o perder vida).
Crea un grupo Ambiente:
Crea un sonido de fondo acorde con el ambiente
Agrega una zona específica del juego en que el ambiente cambie de sonido
Crea un grupo para música: Crea un loop de música de fondo acorde al tono del juego

Para esta tarea se ha abierto el proyecto de Mecánicas 2D y trabajado sobre dicho proyecto.
Se han creado los sonidos correspondientes para cada tipo de evento y posteriormente se ha aplicado cada uno en función de la situación:

En el caso del aterrizaje del personaje:

```cs
private void StopJump()
{
    _isJumping = false;
    _jumpRequested = false;
    _rb.linearVelocity = new Vector2(_rb.linearVelocityX, 0);
    _landSource.Play();
}
```

En el salto:

```cs
void FixedUpdate()
{
    _rb.linearVelocityX = _direction * _speed;

    if (_jumpRequested == true && !_isJumping)
    {
        _rb.AddForce(transform.up * _thrust * (_coins * 0.5f + 1), ForceMode2D.Impulse);
        _isJumping = true;
        _jumpRequested = false;
        _jumpSource.Play();
    }
}
```

En esta práctica no hay sistema de vidas, pero sí de recolección:

```cs
else if (collision.collider.CompareTag("Coin"))
{
    _coins++;
    _coinText.text = _coins.ToString();
    _coinSource.Play();
    Destroy(collision.gameObject);
}
```

Para la música de fondo, se coloca con Play on Awake y loop para el bucle. En el caso del área a reproducir, con utilizar un BoxCollider2D que detecta el área en el que entra el jugador y cambia el sonido a reproducir, tendría el efecto de entrar a una zona de un videojuego.
En definitiva, las diferentes fuentes de sonido se asocian al grupo de SFX para los efectos, la música de fondo en el grupo Music y el sonido de fondo en Ambiente. Se reproducen cuando sea necesario en función de los diferentes eventos disparados y las situaciones del juego.