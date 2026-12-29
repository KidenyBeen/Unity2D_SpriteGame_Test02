# 2D 횡스크롤 슈팅

발판 사이를 이동하며 마우스로 적을 조준하는 2D 슈팅 게임입니다. 하체의 이동 동작과 상체의 조준 동작을 동시에 재생하고, 지형을 통과해 돌진하는 적을 구현했습니다.

## 실행과 조작

- Unity Hub에서 **Unity 2021.3.16f1**로 열고 [Main 씬](Assets/Scenes/Main.unity)을 재생합니다.
- A와 D로 이동하고 Space로 최대 두 번 점프합니다. 마우스로 방향을 정하고 왼쪽 클릭으로 발사합니다.

## 학습 목표와 구현

| 목표 | 구현 방식 |
| --- | --- |
| 이동 중 조준 | [PlayerAnimationControl](Assets/Scriptes/PlayerAnimationControl.cs)에서 마우스의 월드 좌표와 캐릭터 위치의 차이를 구합니다. 각 축의 값을 −1에서 1로 제한해 Animator에 전달하고 상체와 하체 동작을 레이어로 분리했습니다. |
| 지형별 충돌 처리 | [Sprite Shape](Assets/SpriteShape)와 Edge Collider 2D로 맵 외곽을 구성하고 [타일맵](Assets/TileMap)으로 발판을 만들었습니다. 적은 발판을 통과할 수 있도록 물리 레이어를 구분했습니다. |
| 피격 표현 | [Bullet](Assets/Scriptes/Bullet.cs)이 적과 충돌하면 피격 애니메이션을 실행합니다. 빗나간 탄환은 생성 3초 뒤 제거합니다. |

[2D 횡스크롤 슈팅 시연 영상 보기 (YouTube)](https://youtu.be/i6J0yS0OTDo)

## 트러블슈팅 | 넓은 맵에서 적이 돌아오지 않는 문제

적이 외곽 경계에 닿을 때만 돌진 방향을 바꾸도록 했더니, 맵이 넓어질수록 다음 공격까지 오래 걸렸습니다. 경계를 벗어나면 방향을 다시 정할 기회도 없었습니다.

[EnemyAnimation](Assets/Scriptes/EnemyAnimation.cs)에 2초마다 플레이어의 현재 위치를 기준으로 방향을 다시 계산하는 처리를 추가했습니다. 경계에 도달하지 않아도 다시 플레이어를 향해 돌진하며, 맵 밖에서도 안쪽으로 돌아올 수 있습니다.

## 사용 에셋

- [Robotboy 스프라이트](Assets/Robotboy-Sprites)와 [Boris 이미지](Assets/Boris.png)를 캐릭터와 적의 애니메이션에 활용했습니다.
- [Brutal 2D Adventure Jungle](Assets/Brutal%202D%20Adventure%20Jungle)의 그래픽을 지형 구성에 사용했습니다.

## 제한사항

피격 모션은 구현했지만 남은 체력과 스테이지 진행도를 표시하는 UI는 없습니다. 적의 공격 패턴과 발판 배치의 다양성도 제한적입니다. 기말 보고서에 함께 수록한 3D 내비게이션 실습은 이 저장소의 범위에서 제외했습니다.
