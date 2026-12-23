# Настройка сцены Unity

1. Создайте проект Unity 6 с шаблоном **Universal 3D (URP)**.
2. Перенесите папку `Assets/Scripts` в папку Assets нового проекта.
3. Для автомобиля создайте Rigidbody, четыре WheelCollider и визуальные модели колёс. Назначьте их в VehicleController.
4. Создайте пустой объект GameSession и добавьте GameSession.cs.
5. Добавьте на автомобиль FuelTank и MileageReward. Для заправки создайте триггер с GasStation.
6. Создайте две камеры: chaseCamera (за автомобилем) и cockpitCamera (в салоне), назначьте их в CameraSwitcher.
7. Для трафика создайте waypoint-маршруты и назначьте точки в TrafficWaypointAI.
8. Для мобильного UI используйте EventTrigger/Unity UI Buttons и вызовы SetSteering, SetThrottle, SetBrake.
9. Настройте URP Quality: тени, HDR, MSAA 2x/4x на ПК; на Android используйте масштаб рендера и ограничение теней.
10. Добавьте сцену в Build Profiles и проверьте отдельно Windows и Android.

Это фундаментальные системы, не готовая игровая сцена. Нужны модели, материалы, аудио, анимация, UI и физическая настройка WheelCollider.
