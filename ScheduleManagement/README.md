# 일정 관리 프로그램 요구사항

##  1. 개발 기본

- 학생은 본인에게 맞는 언어를 선택하여 일정 관리 프로그램을 개발한다.
- 선택 언어는 C#이다.
- 프로그램은 콘솔 기반으로 구현한다.
- 일정 데이터는 프로그램 실행 중 메모리에서 관리되며, 파일 저장, 데이터베이스, GUI 기능은 필수로 요구하지 않는다.
- 이후 정리된 자료의 식별자 명칭은 C# 언어를 기준으로 정리된 것으로 각 언어의 표기법을 준수하여 작성하는 것을 원칙으로 한다.

## 2. 일정 구조

- 프로그램에는 모든 일정이 공통으로 따르는 기준 클래스 ScheduleItem이 있어야 한다.
  - ScheduleItem은 모든 일정이 공통으로 가지는 속성과 기능을 포함해야 한다.
  - ScheduleItem은 실제 일정 등록 시 사용자가 직접 선택하는 일정 종류가 아니다.

## 3. 속성 

- 모든 일정은 다음 속성을 반드시 가져야 한다.
  - id
  - title
  - description
  - startDate
  - endDate
  - startTime
  - endTime
  - priority
  - createdAt
  - updatedAt
  - isCompleted


- 각 일정 종류는 공통 속성 외에 다음 고유 속성을 반드시 가져야 한다.
  - GeneralSchedule
    - category, place, memo
  - MeetingSchedule
    - location, participants, agenda, host
  - TaskSchedule
    - deadline, progress, taskStatus, assignedTo
  - ReminderSchedule
    - reminderTime, reminderMessage, notificationType, isReminderSent

## 4. 속성 값 검증

- id는 일정 생성 시 자동으로 부여하며 중독될 수 없다.
- title은 비어 있을 수 없다.
- startDate, endDate, deadline은 YYYY-MM-DD 형식을 사용한다.
- startTime, endTime, reminderTime은 HH:mm 형식을 사용한다.
- endDate는 startDate 보다 빠를 수 없다.
- 같은 날씨인 경우 endTime은 startTime 보다 빠를 수 없다.
- priority는 LOW, MEDIUM, HIGH 중 하나만 사용할 수 있다.
- progress는 0 이상 100 이하의 정수여야 한다.
- taskStatus는 TODO, IN_PROGRESS, DONE 중 하나만 사용할 수 있다.
- notificationType은 POPUP, SOUND, MESSAGE 중 하나만 사용할 수 있다.

## 5. 일정 목록 관리

- 프로그램은 등록된 모든 일정을 하나의 목록에서 관리해야 한다.
  - 일정 종류별로 generalList, meetingList, taskList, reminderList처럼 별도 목록을 만들어 관리하지 않는다.
  - 하나의 목록에 GeneralSchedule, MeetingSchedule, TaskSchedule, ReminderSchedule 객체가 함께 저장될 수 있어야 한다.
  - 일정 목록은 ScheduleItem을 기준으로 관리할 수 잇어야 한다.
- 전체 일정 조회, 검색 결과 출력, 정렬 결과 출력은 같은 목록을 기준으로 처리해야 한다.
- 일정 종류가 추가되더라도 일정 목록 관리 구조가 크게 바뀌지 않도록 설계해야 한다.

## 6. 일정별 출력

- 모든 일정은 자신의 정보를 출력하는 displayInfo 기능을 가져야 한다.
  - 전체 일정 조회 시 프로그램은 목록에 들어 있는 각 일정의 displayInfo를 호출해야 한다.
  - displayInfo 를 호출하는 방식은 모든 일정에 대해 동일해야 한다.
- 출력 결과는 일정 종류에 따라 달라야 한다.
- 전체 일정 조회 기능에서 일정 종류별로 긴 조건문을 작성하여 출력 내용을 직접 나누는 방식은 사용하지 않는다.
- 각 일정 객체가 자기 종류에 맞는 출력 내용을 스스로 처리하도록 구성해야 한다.

## 7. 일정별 동착 차이

- 모든 일정은 자신의 일정 종류를 반환하는 getScheduleType 기능을 가져야 한다.
  - getScheduleType은 일정 종류에 따라 각각 다른 값을 반환해야 한다.
- 모든 일정은 완료 처리 기능인 markAsCompleted를 가져야 한다.
  - 일반 일정, 회의 일정, 알림 일정은 완료 처리 시 isCompleted를 true로 변경한다.
  - 할 일 일정은 완료 처리 시 isCompleted를 true로 변경하고, progress를 100으로 변경하며, taskStatus를 DONE으로 변경해야 한다.
- 모든일정은 알림 실행 기능인 notifyUSer를 가질 수 있어야 한다.
  - 알림 일정은 notifyUser가 실행되면 reminderMessage를 출력하고 isReminderSent를 true로 변경해야 한다.
  - 알림 일정이 아닌 일정에서 notifyUser가 실행되면 알림 대상이 아니라는 안내 메시지를 출력해야 한다.

## 8. 필수 기능

- 프로그램은 다음 기능을 반드시 제공해야 한다, 기능별 메서드명은 아래와 같음
  - 일정 등록 - addSchedule
  - 전체 일정 조회 -displayAllSchedules
  - 일정 상세 조회 -displayScheduleById
  - 일정 수정 - updatesSchedule
  - 일정 삭제 - deleteSchedule
  - 일정 완료 처리 -completeSchedule
  - 제목 검색 - searchByTitle
  - 날짜 검색 - searchByDate
  - 중요도 검색 - searchByPriority
  - 날짜순 정렬 - sortByCompletion
  - 중요도순 정렬 - sortByPriority
  - 완료 여부순 정렬 - sortByCompletion
  - 일정 충돌 확인 - checkConflict
  - 알림 실행 - runNotification
- 프로그램은 다음 메뉴를 제공해야 한다.
  1. 일정 등록
  2. 전체 일정 조회
  3. 일정 상세 조회
  4. 일정 수정
  5. 일정 삭제
  6. 일정 완료 처리
  7. 제목 검색
  8. 날짜 검색
  9. 중요도 검색
  10. 날짜순 정렬
  11. 중요도순 정렬
  12. 완료도 여부순 정렬